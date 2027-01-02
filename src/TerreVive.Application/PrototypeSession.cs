using System.Diagnostics;
using TerreVive.Domain;

namespace TerreVive.Application;

public sealed class PrototypeSession
{
    public const int TicksPerSecond = 60;
    public const int MaxNpcCount = 10000;
    public const int DefaultSeed = 42;
    public const int MovePeriod = 12;
    public const int DefaultDecisionPeriod = 30;

    private readonly TickScheduler scheduler = new();
    private readonly DeterministicRandom random;
    private readonly Dictionary<int, Queue<Direction>> paths = new();
    private readonly Dictionary<int, (GridPosition From, long Tick, int Duration)> movements = new();
    private readonly Dictionary<int,long> nextMovement = new();
    private readonly Dictionary<int,NpcIntent> previousIntents = new();
    private readonly int npcCount;
    private readonly int movementPeriod;
    private readonly int decisionPeriod;
    private Direction? input;
    private double pendingTicks;

    public World World { get; }
    public Gameplay Gameplay { get; }
    public CommunitySystem Communities { get; }
    public bool IsRunning { get; set; }
    public bool PlayerDead => !Gameplay.Actor(World.PlayerId).IsAlive;
    public string Message { get; private set; } = "EXPLORER";
    public long TickCount => scheduler.TickCount;
    private bool manualPause;
    public PrototypeScreen Screen { get; private set; }
    public bool IsPaused { get => manualPause || Screen != PrototypeScreen.None || PlayerDead; set => manualPause = value; }
    public int VirtualSecondsOfDay => (int)((TickCount % 86400 + 7 * 3600) % 86400);

    public void ToggleScreen(PrototypeScreen screen)
    {
        if (screen == PrototypeScreen.None) { CloseScreen(); return; }
        Screen = Screen == screen ? PrototypeScreen.None : screen;
    }

    public void CloseScreen() => Screen = PrototypeScreen.None;
    public DiagnosticMeasurements Measurements { get; } = new();
    public string VirtualTime
    {
        get
        {
            var seconds = VirtualSecondsOfDay;
            return $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
        }
    }

    public PrototypeSession(int npcCount = 0, int seed = DefaultSeed, int movementPeriod = MovePeriod,
        int decisionPeriod = DefaultDecisionPeriod) : this(npcCount,seed,movementPeriod,decisionPeriod,null) { }

    private PrototypeSession(int npcCount,int seed,int movementPeriod,int decisionPeriod,SessionSnapshot? snapshot)
    {
        if (npcCount < 0 || npcCount > MaxNpcCount) throw new ArgumentOutOfRangeException(nameof(npcCount));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movementPeriod);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(decisionPeriod);
        this.npcCount = npcCount;
        this.movementPeriod = movementPeriod;
        this.decisionPeriod = decisionPeriod;
        random = snapshot is null ? new(seed) : DeterministicRandom.Restore(snapshot.RandomState);

        if (snapshot is null)
        {

        int size = npcCount <= 100 ? 32 : npcCount <= 500 ? 64 : npcCount <= 1000 ? 96 :
            npcCount <= 5000 ? 224 : 320;
        World = new World(new GridPosition(8, 8, 0), seed, size);
        SpawnNpcs();
        Gameplay = new(World);
        Communities = new(World,Gameplay);
        var playerBag = Gameplay.Actor(0).Inventory;
        foreach (var item in new[] { ItemKind.Axe, ItemKind.Pickaxe, ItemKind.Sword, ItemKind.Shield, ItemKind.Bandage })
            playerBag.TryAdd(item);
        playerBag.TryEquip(ItemKind.Axe);
        playerBag.TryEquip(ItemKind.Shield);
        for (int id = 1; id <= npcCount; id++)
        {
            if (id % 4 != 0) continue;
            var bag = Gameplay.Actor(id).Inventory;
            bag.TryAdd(ItemKind.Axe); bag.TryEquip(ItemKind.Axe);
        }
        SeedCommunities();
        }
        else
        {
            World = World.Restore(snapshot.World);
            Gameplay = Gameplay.Restore(World,snapshot.Gameplay);
            Communities = CommunitySystem.Restore(World,Gameplay,snapshot.Communities);
            RestoreRuntime(snapshot);
        }

        scheduler.Register(1, Gameplay.Tick);
        scheduler.Register(6, _ => Recover(0));
        for (int phase = 0; phase < Math.Min(npcCount,6); phase++)
        {
            int group = phase;
            scheduler.Register(6, _ => { for (int id = group+1; id <= npcCount; id += 6) Recover(id); },group);
        }
        for (int phase = 0; phase < Math.Min(npcCount,600); phase++)
        {
            int group = phase;
            scheduler.Register(600, _ => { for (int id = group+1; id <= npcCount; id += 600)
                Gameplay.Actor(id).UpdateEnergy(Daylight.IsDay(VirtualSecondsOfDay)); },group);
        }

        // Movement has a stable order: player, then NPCs by identifier.
        scheduler.Register(movementPeriod, MoveCharacters);
        if (movementPeriod > 1) scheduler.Register(Math.Max(1,movementPeriod/2), tick =>
        {
            if (tick % movementPeriod != 0 && IsRunning && input is Direction direction &&
                Gameplay.Actor(0).Stamina >= RunCost && Move(0,direction,tick)) Gameplay.Actor(0).TrySpend(RunCost);
        });
        // Spread decisions across ticks, one group per phase.
        for (int phase = 0; phase < Math.Min(npcCount, decisionPeriod); phase++)
        {
            int group = phase;
            scheduler.Register(decisionPeriod, _ => Decide(group, decisionPeriod), group);
        }
    }

    public SessionSnapshot Capture() => new(1,npcCount,movementPeriod,decisionPeriod,TickCount,
        random.State,pendingTicks,manualPause,Screen,IsRunning,input,Message,World.Capture(),Gameplay.Capture(),Communities.Capture(),
        paths.Select(pair=>new PathSnapshot(pair.Key,pair.Value.ToArray())).ToArray(),
        movements.Select(pair=>new MovementSnapshot(pair.Key,pair.Value.From,pair.Value.Tick,pair.Value.Duration)).ToArray(),
        nextMovement.Select(pair=>new MovementDeadline(pair.Key,pair.Value)).ToArray(),
        previousIntents.Select(pair=>new IntentSnapshot(pair.Key,pair.Value)).ToArray());

    public static PrototypeSession Restore(SessionSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Version!=1 || snapshot.Tick<0 || !double.IsFinite(snapshot.PendingTicks) ||
            snapshot.PendingTicks<0 || snapshot.PendingTicks>=1 || !Enum.IsDefined(snapshot.Screen) ||
            snapshot.Input is Direction direction && !Enum.IsDefined(direction))
            throw new ArgumentException("Invalid or unsupported save");
        return new(snapshot.NpcCount,0,snapshot.MovementPeriod,snapshot.DecisionPeriod,snapshot);
    }

    private void RestoreRuntime(SessionSnapshot snapshot)
    {
        scheduler.RestoreTick(snapshot.Tick);
        pendingTicks=snapshot.PendingTicks; manualPause=snapshot.ManualPause; Screen=snapshot.Screen;
        IsRunning=snapshot.IsRunning; input=snapshot.Input; Message=snapshot.Message ?? "CHARGE";
        if (snapshot.Gameplay.Actors.Length != npcCount+1 || snapshot.Gameplay.Actors.Any(a=>a.Id>npcCount))
            throw new ArgumentException("Invalid actor population");
        foreach (var path in snapshot.Paths)
            if (path.Id<1 || path.Id>npcCount || path.Directions.Any(direction=>!Enum.IsDefined(direction)) ||
                !paths.TryAdd(path.Id,new(path.Directions))) throw new ArgumentException("Invalid path");
        if (paths.Count!=npcCount) throw new ArgumentException("Missing paths");
        foreach (var move in snapshot.Movements)
            if (move.Id<0 || move.Id>npcCount || move.Tick<0 || move.Tick>snapshot.Tick || move.Duration<=0 ||
                !movements.TryAdd(move.Id,(move.From,move.Tick,move.Duration))) throw new ArgumentException("Invalid animation state");
        foreach (var deadline in snapshot.Deadlines)
            if (deadline.Id<0 || deadline.Id>npcCount || deadline.Tick<0 || !nextMovement.TryAdd(deadline.Id,deadline.Tick))
                throw new ArgumentException("Invalid movement deadline");
        foreach (var intent in snapshot.Intents)
            if (intent.Id<1 || intent.Id>npcCount || !Enum.IsDefined(intent.Intent) || !previousIntents.TryAdd(intent.Id,intent.Intent))
                throw new ArgumentException("Invalid intent");
    }

    private void SeedCommunities()
    {
        // Scenario setup, not the construction/founding gameplay.
        var ids=World.Characters.Where(pair=>pair.Key!=0).OrderBy(pair=>pair.Value.X).ThenBy(pair=>pair.Value.Y)
            .ThenBy(pair=>pair.Key).Select(pair=>pair.Key).ToArray();
        int groups=Math.Min(3,ids.Length);
        for (int group=0;group<groups;group++)
        {
            var members=ids[(group*ids.Length/groups)..((group+1)*ids.Length/groups)];
            var anchor=group==0 ? new GridPosition(World.Position.X+4,World.Position.Y,0) : World.Characters[members[members.Length/2]];
            bool placed=false;
            for (int radius=0;radius<=32 && !placed;radius++)
            for (int y=-radius;y<=radius && !placed;y++)
            for (int x=-radius;x<=radius && !placed;x++)
            {
                if (Math.Max(Math.Abs(x),Math.Abs(y))!=radius) continue;
                var position=new GridPosition(anchor.X+x,anchor.Y+y,0);
                if (Math.Abs(position.X-World.Position.X)+Math.Abs(position.Y-World.Position.Y)<=2) continue;
                if (!World.IsFree(position) || !World.TryGetTerrain(position,out var terrain) || terrain!=TerrainType.Grass) continue;
                placed=Communities.TryCreate(group+1,group+1,group==2?CommunityKind.Camp:CommunityKind.Village,position,members);
            }
        }
    }

    public void Report(string message) => Message=message;

    public static PrototypeSession FromEnvironment()
    {
        var value = Environment.GetEnvironmentVariable("TERRE_VIVE_NPCS");
        if (string.IsNullOrWhiteSpace(value)) return new(10);
        if (!int.TryParse(value, out var count) || count < 0 || count > MaxNpcCount)
            throw new ArgumentException($"TERRE_VIVE_NPCS must be an integer from 0 to {MaxNpcCount}.");
        return new(count);
    }

    private void SpawnNpcs()
    {
        var cells = new List<GridPosition>();
        for (int y = 0; y < World.Height; y++)
        for (int x = 0; x < World.Width; x++)
        {
            var p = new GridPosition(x, y, 0);
            if (World.IsFree(p) && Math.Abs(x - 8) + Math.Abs(y - 8) > 2) cells.Add(p);
        }
        if (cells.Count < npcCount)
            throw new InvalidOperationException("Not enough walkable cells for this population.");
        for (int i = 0; i < npcCount; i++)
        {
            int index = random.Next(i, cells.Count);
            (cells[i], cells[index]) = (cells[index], cells[i]);
            World.TryAddNpc(i + 1, cells[i]);
            paths.Add(i + 1, new());
        }
    }

    public void Advance(double elapsedSeconds, Direction? direction)
    {
        if (!double.IsFinite(elapsedSeconds) || elapsedSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
        if (IsPaused) return;
        pendingTicks += elapsedSeconds * TicksPerSecond;
        while (pendingTicks >= 1 - 1e-9)
        {
            pendingTicks = Math.Max(0, pendingTicks - 1);
            Tick(direction);
        }
    }

    public void Tick(Direction? direction)
    {
        if (IsPaused) return;
        input = direction;
        if (direction is Direction intended) Gameplay.TryOrient(0,intended.ToFacing());
        var start = Stopwatch.GetTimestamp();
        scheduler.Tick();
        Measurements.RecordTick(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }

    private void MoveCharacters(long tick)
    {
        if (input is Direction direction && Move(World.PlayerId, direction, tick) && IsRunning && Gameplay.Actor(0).Stamina >= RunCost)
            Gameplay.Actor(0).TrySpend(RunCost);
        for (int id = 1; id <= npcCount; id++)
        {
            if (!Gameplay.CanMove(id) || tick < nextMovement.GetValueOrDefault(id)) continue;
            var path = paths[id];
            if (path.Count == 0) continue;
            if (Move(id, path.Peek(), tick)) path.Dequeue();
            else path.Clear();
        }
    }

    private bool Move(int id, Direction direction, long tick)
    {
        if (!Gameplay.CanMove(id) || tick < nextMovement.GetValueOrDefault(id) || !World.Characters.TryGetValue(id,out var from)) return false;
        Gameplay.TryOrient(id,direction.ToFacing());
        if (!World.TryMove(id, direction)) return false;
        var bag = Gameplay.Actor(id).Inventory;
        int duration = id == 0 && IsRunning && Gameplay.Actor(0).Stamina >= RunCost ? Math.Max(1,movementPeriod/2) : movementPeriod;
        if (bag.Weight * 5 >= bag.Capacity * 4) duration += Math.Max(1,duration/2);
        nextMovement[id] = tick + duration;
        movements[id] = (from, tick, duration);
        return true;
    }

    private void Decide(int group, int period)
    {
        for (int id = group + 1; id <= npcCount; id += period)
        {
            if (!World.Characters.TryGetValue(id,out var from)) continue;
            var intent = NpcIntentFor(id);
            if (previousIntents.TryGetValue(id,out var previous) && previous != intent) paths[id].Clear();
            previousIntents[id] = intent;
            if (intent is NpcIntent.Sleep or NpcIntent.Rest || !Gameplay.CanMove(id)) { paths[id].Clear(); continue; }
            if (intent==NpcIntent.Deliver && Communities.ForActor(id) is Community home)
            {
                if (World.IsAdjacent(id,home.Building))
                {
                    paths[id].Clear();
                    Gameplay.TryOrient(id,FacingExtensions.FromOffset(home.Building.X-from.X,home.Building.Y-from.Y));
                    if (!Communities.TryDeposit(id,ItemKind.Wood)) Communities.TryDeposit(id,ItemKind.Stone);
                }
                else if (paths[id].Count==0)
                {
                    foreach (var direction in Enum.GetValues<Direction>())
                    {
                        var route=Pathfinder.Find(World,id,home.Building.Step(direction),maxExpanded:512);
                        if (route is { Length:>0 }) { paths[id]=new(route); break; }
                    }
                }
                continue;
            }
            if (intent == NpcIntent.Flee && Gameplay.Actor(id).ThreatId is int danger && World.Characters.TryGetValue(danger,out var hazard))
            {
                if (paths[id].Count > 0) continue;
                var escape = new GridPosition(from.X+Math.Sign(from.X-hazard.X)*4, from.Y+Math.Sign(from.Y-hazard.Y)*4,from.Z);
                var route = Pathfinder.Find(World,id,escape,maxExpanded:128);
                if (route is { Length: > 0 }) paths[id] = new(route);
                else
                {
                    int Distance(GridPosition p) => Math.Abs(p.X-hazard.X)+Math.Abs(p.Y-hazard.Y);
                    foreach (var direction in Enum.GetValues<Direction>())
                        if (World.IsFree(from.Step(direction)) && Distance(from.Step(direction)) > Distance(from))
                        { paths[id].Enqueue(direction); break; }
                }
                continue;
            }
            if (intent == NpcIntent.Defend && Gameplay.Actor(id).ThreatId is int threat && World.Characters.TryGetValue(threat,out var enemy))
            {
                paths[id].Clear();
                if (World.IsAdjacent(id,enemy,true))
                {
                    Gameplay.TryOrient(id,FacingExtensions.FromOffset(enemy.X-from.X,enemy.Y-from.Y));
                    Gameplay.TryAttack(id,TickCount);
                }
                else
                {
                    foreach (var direction in Enum.GetValues<Direction>())
                    {
                        var pursuit = Pathfinder.Find(World,id,enemy.Step(direction),maxExpanded:128);
                        if (pursuit is { Length: > 0 }) { paths[id] = new(pursuit); break; }
                    }
                }
                continue;
            }
            if (paths[id].Count > 0) continue;
            if (intent == NpcIntent.Gather)
            {
                bool started = false;
                foreach (var direction in Enum.GetValues<Direction>())
                {
                    if (!World.CanExtract(id,from.Step(direction),Gameplay.Actor(id).Inventory.MainHand)) continue;
                    Gameplay.TryOrient(id,direction.ToFacing());
                    if (Gameplay.TryExtract(id,TickCount)) { started = true; break; }
                }
                if (started) continue;
            }
            var goal = new GridPosition(
                from.X + random.Next(-8, 9),
                from.Y + random.Next(-8, 9), 0);
            var path = Pathfinder.Find(World, id, goal, maxExpanded: 512);
            if (path is { Length: > 0 }) paths[id] = new(path);
        }
    }

    public NpcIntent NpcIntentFor(int id)
    {
        var intent=Gameplay.IntentFor(id);
        return (intent is NpcIntent.Explore or NpcIntent.Gather) && Communities.ShouldDeliver(id) ? NpcIntent.Deliver : intent;
    }

    private int RunCost => 3 + Gameplay.Actor(0).Inventory.Weight / 10;

    private void Recover(int id)
    {
        if (id == 0 && IsRunning && input is not null && Gameplay.Actor(0).Stamina >= RunCost) return;
        if (Gameplay.CurrentActivity(id) != ActorActivity.Attack && !Gameplay.IsGuarding(id))
            Gameplay.Actor(id).Recover(1);
    }

    private bool Command(bool success,string accepted,string rejected)
    {
        Message = success ? accepted : rejected;
        return success;
    }

    public bool TryOrient(Facing facing) => !IsPaused && Gameplay.TryOrient(0,facing);
    public bool TryAttack() => !IsPaused && Command(Gameplay.TryAttack(0,TickCount),"ATTAQUE","ATTAQUE IMPOSSIBLE");
    public bool TryExtract() => !IsPaused && Command(Gameplay.TryExtract(0,TickCount),"EXTRACTION","OUTIL OU CIBLE");
    public bool SetGuard(bool active) => Gameplay.SetGuard(0,active && !IsPaused);
    public bool TryAttack(GridPosition target) => !IsPaused && Command(Gameplay.TryAttack(0,target,TickCount),"ATTAQUE","ATTAQUE IMPOSSIBLE");
    public bool TryExtract(GridPosition target) => !IsPaused && Command(Gameplay.TryExtract(0,target,TickCount),"EXTRACTION","OUTIL OU CIBLE");
    public bool TryBandage() => !IsPaused && Command(Gameplay.TryBandage(0,TickCount),"SOIN EN COURS","SOIN IMPOSSIBLE");
    public bool TryPickup() => !IsPaused && Gameplay.CanMove(0) && Command(World.TryPickup(0,Gameplay.Actor(0).Inventory),"OBJET RAMASSE","RIEN OU SAC PLEIN");
    public bool TryDrop(ItemKind item) => !PlayerDead && Gameplay.CanMove(0) &&
        Command(World.TryDrop(0,Gameplay.Actor(0).Inventory,item),"OBJET DEPOSE","DEPOT IMPOSSIBLE");
    public bool TryEquip(ItemKind? item) => !PlayerDead && Command(Gameplay.TryEquip(0,item,TickCount),"EQUIPER - FERMER","EQUIPEMENT IMPOSSIBLE");
    public bool SetGuard(GridPosition target,bool active) => Gameplay.SetGuard(0,target,active && !IsPaused);

    // Presentation-only coordinates, in cells; logical occupancy remains discrete.
    public (float X, float Y) VisualPosition(int id)
    {
        var to = World.Characters.TryGetValue(id,out var position) ? position : World.Position;
        if (!movements.TryGetValue(id, out var move)) return (to.X, to.Y);
        var progress = (float)Math.Clamp((TickCount - move.Tick + pendingTicks) / move.Duration, 0, 1);
        return (move.From.X + (to.X - move.From.X) * progress,
                move.From.Y + (to.Y - move.From.Y) * progress);
    }

    public (Direction Direction, int Frame) VisualAnimation(int id)
    {
        if (!movements.TryGetValue(id, out var movement)) return (Direction.South, 0);
        var to = World.Characters[id];
        var direction = to.X > movement.From.X ? Direction.East :
            to.X < movement.From.X ? Direction.West :
            to.Y < movement.From.Y ? Direction.North : Direction.South;
        var elapsed = TickCount - movement.Tick + pendingTicks;
        int frame = elapsed >= movement.Duration ? 0 : 1 + (int)(elapsed * 3 / movement.Duration);
        return (direction, frame);
    }
}
