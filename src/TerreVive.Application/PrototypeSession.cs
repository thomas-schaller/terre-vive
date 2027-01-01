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
    private readonly Random random;
    private readonly Dictionary<int, Queue<Direction>> paths = new();
    private readonly Dictionary<int, (GridPosition From, long Tick)> movements = new();
    private readonly int npcCount;
    private readonly int movementPeriod;
    private Direction? input;
    private double pendingTicks;

    public World World { get; }
    public long TickCount => scheduler.TickCount;
    private bool manualPause;
    public PrototypeScreen Screen { get; private set; }
    public bool IsPaused { get => manualPause || Screen != PrototypeScreen.None; set => manualPause = value; }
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
        int decisionPeriod = DefaultDecisionPeriod)
    {
        if (npcCount < 0 || npcCount > MaxNpcCount) throw new ArgumentOutOfRangeException(nameof(npcCount));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movementPeriod);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(decisionPeriod);
        this.npcCount = npcCount;
        this.movementPeriod = movementPeriod;
        random = new(seed);

        int size = npcCount <= 100 ? 32 : npcCount <= 500 ? 64 : npcCount <= 1000 ? 96 :
            npcCount <= 5000 ? 224 : 320;
        World = new World(new GridPosition(8, 8, 0), seed, size);
        SpawnNpcs();

        // Movement has a stable order: player, then NPCs by identifier.
        scheduler.Register(movementPeriod, MoveCharacters);
        // Spread decisions across ticks, one group per phase.
        for (int phase = 0; phase < Math.Min(npcCount, decisionPeriod); phase++)
        {
            int group = phase;
            scheduler.Register(decisionPeriod, _ => Decide(group, decisionPeriod), group);
        }
    }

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
        var start = Stopwatch.GetTimestamp();
        scheduler.Tick();
        Measurements.RecordTick(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }

    private void MoveCharacters(long tick)
    {
        if (input is Direction direction) Move(World.PlayerId, direction, tick);
        for (int id = 1; id <= npcCount; id++)
        {
            var path = paths[id];
            if (path.Count == 0) continue;
            if (Move(id, path.Peek(), tick)) path.Dequeue();
            else path.Clear();
        }
    }

    private bool Move(int id, Direction direction, long tick)
    {
        var from = World.Characters[id];
        if (!World.TryMove(id, direction)) return false;
        movements[id] = (from, tick);
        return true;
    }

    private void Decide(int group, int period)
    {
        for (int id = group + 1; id <= npcCount; id += period)
        {
            if (paths[id].Count > 0) continue;
            var from = World.Characters[id];
            var goal = new GridPosition(
                from.X + random.Next(-8, 9),
                from.Y + random.Next(-8, 9), 0);
            var path = Pathfinder.Find(World, id, goal, maxExpanded: 512);
            if (path is { Length: > 0 }) paths[id] = new(path);
        }
    }

    // Presentation-only coordinates, in cells; logical occupancy remains discrete.
    public (float X, float Y) VisualPosition(int id)
    {
        var to = World.Characters[id];
        if (!movements.TryGetValue(id, out var move)) return (to.X, to.Y);
        var progress = (float)Math.Clamp((TickCount - move.Tick + pendingTicks) / movementPeriod, 0, 1);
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
        int frame = elapsed >= movementPeriod ? 0 : 1 + (int)(elapsed * 3 / movementPeriod);
        return (direction, frame);
    }
}
