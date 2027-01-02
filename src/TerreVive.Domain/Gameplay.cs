namespace TerreVive.Domain;

public enum NpcIntent { Explore, Sleep, Defend, Gather, Rest, Flee, Deliver }
public enum ActorActivity { Attack, Extract, Bandage, Equip }

public sealed class Gameplay
{
    private readonly World world;
    private readonly Dictionary<int,ActorState> actors = new();
    private readonly Dictionary<int,ActionState> actions = new();
    private readonly Dictionary<int,GridPosition> guards = new();
    private sealed record ActionState(ActorActivity Type, GridPosition Target, long Impact, long End, ItemKind? Item = null, bool Resolved = false);
    public event Action<int>? ActorDied;
    public Gameplay(World world)
    {
        this.world = world;
        foreach (var id in world.Characters.Keys) actors.Add(id,new(id != 0,id % 2 == 0));
    }
    public GameplaySnapshot Capture() => new(actors.Select(pair=>pair.Value.Capture(pair.Key)).ToArray(),
        actions.Select(pair=>new ActivitySnapshot(pair.Key,pair.Value.Type,pair.Value.Target,pair.Value.Impact,pair.Value.End,pair.Value.Item,pair.Value.Resolved)).ToArray(),
        guards.Select(pair=>new CharacterLocation(pair.Key,pair.Value)).ToArray());

    public static Gameplay Restore(World world,GameplaySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var game = new Gameplay(world);
        game.actors.Clear();
        foreach (var actor in snapshot.Actors)
        {
            if (actor.Id < 0 || actor.Npc != (actor.Id != 0) || actor.Health > 0 != world.Characters.ContainsKey(actor.Id) ||
                !game.actors.TryAdd(actor.Id,ActorState.Restore(actor)))
                throw new ArgumentException("Invalid actor identity or occupancy");
        }
        if (!game.actors.ContainsKey(0) || world.Characters.Keys.Any(id=>!game.actors.ContainsKey(id))) throw new ArgumentException("Missing actor");
        var legacyFacing = snapshot.Actors.Where(actor=>actor.Facing is null).Select(actor=>actor.Id).ToHashSet();
        foreach (var action in snapshot.Activities)
        {
            if (!world.Characters.ContainsKey(action.Id) || !Enum.IsDefined(action.Type) || action.Impact < 0 ||
                action.End < action.Impact || !game.actions.TryAdd(action.Id,new(action.Type,action.Target,action.Impact,action.End,action.Item,action.Resolved)))
                throw new ArgumentException("Invalid activity");
            if (legacyFacing.Contains(action.Id) && action.Type is ActorActivity.Attack or ActorActivity.Extract &&
                world.IsAdjacent(action.Id,action.Target,true))
            {
                var from=world.Characters[action.Id];
                game.Actor(action.Id).Facing=FacingExtensions.FromOffset(action.Target.X-from.X,action.Target.Y-from.Y);
            }
        }
        foreach (var guard in snapshot.Guards)
        {
            if (!world.Characters.ContainsKey(guard.Id) || !world.IsAdjacent(guard.Id,guard.Position,true) ||
                !game.guards.TryAdd(guard.Id,guard.Position)) throw new ArgumentException("Invalid guard");
            if (legacyFacing.Contains(guard.Id))
            {
                var from=world.Characters[guard.Id];
                game.Actor(guard.Id).Facing=FacingExtensions.FromOffset(guard.Position.X-from.X,guard.Position.Y-from.Y);
            }
            if (game.FrontOf(guard.Id)!=guard.Position) throw new ArgumentException("Invalid guard facing");
        }
        return game;
    }

    public ActorState Actor(int id) => actors[id];
    public bool IsBusy(int id) => actions.ContainsKey(id);
    public bool CanMove(int id) => actors.TryGetValue(id,out var actor) && actor.IsAlive && !actor.Sleeping &&
        !actions.ContainsKey(id) && !guards.ContainsKey(id);
    public ActorActivity? CurrentActivity(int id) => actions.TryGetValue(id,out var state) ? state.Type : null;
    public bool IsGuarding(int id) => guards.ContainsKey(id);
    public GridPosition? ActionTarget(int id) => actions.TryGetValue(id,out var state) ? state.Target : null;
    public GridPosition FrontOf(int id) => world.Characters[id].Step(Actor(id).Facing);
    public bool TryOrient(int id,Facing facing)
    {
        if (!Enum.IsDefined(facing) || !actors.TryGetValue(id,out var actor) || !actor.IsAlive ||
            actor.Sleeping || actions.ContainsKey(id)) return false;
        actor.Facing=facing;
        if (guards.ContainsKey(id)) guards[id]=FrontOf(id);
        return true;
    }
    public bool TryAttack(int id,long tick) => CanMove(id) && TryAttack(id,FrontOf(id),tick);
    public bool TryExtract(int id,long tick) => CanMove(id) && TryExtract(id,FrontOf(id),tick);
    public bool SetGuard(int id,bool active) => !active ? SetGuard(id,default,false) :
        actors.TryGetValue(id,out var actor) && actor.IsAlive && SetGuard(id,FrontOf(id),true);
    public bool TryAttack(int id, GridPosition target, long tick)
    {
        if (!CanMove(id) || target != FrontOf(id)) return false;
        var actor = Actor(id);
        if (actor.Inventory.MainHand is not null && actor.Inventory.MainIntegrity == 0) return false;
        if (!actor.TrySpend(8)) return false;
        actions[id] = new(ActorActivity.Attack,target,tick+6,tick+12);
        return true;
    }
    public bool TryExtract(int id,GridPosition target,long tick)
    {
        if (!CanMove(id) || target != FrontOf(id)) return false;
        var bag = Actor(id).Inventory;
        if (!world.CanExtract(id,target,bag.MainHand) || bag.MainIntegrity == 0) return false;
        if (!Actor(id).TrySpend(6)) return false;
        actions[id] = new(ActorActivity.Extract,target,tick+60,tick+60);
        return true;
    }
    public bool TryBandage(int id,long tick)
    {
        if (!CanMove(id) || Actor(id).Health == 100 || Actor(id).Inventory.Count(ItemKind.Bandage) == 0) return false;
        actions[id] = new(ActorActivity.Bandage,default,tick+120,tick+120);
        return true;
    }
    public bool TryEquip(int id,ItemKind? item,long tick)
    {
        if (!CanMove(id) || item is not null && (Actor(id).Inventory.Count(item.Value) == 0 ||
            item is not (ItemKind.Axe or ItemKind.Pickaxe or ItemKind.Sword or ItemKind.Shield))) return false;
        actions[id] = new(ActorActivity.Equip,default,tick+30,tick+30,item);
        return true;
    }
    public bool SetGuard(int id,GridPosition target,bool active)
    {
        if (!active) { guards.Remove(id); return true; }
        if (!actors.TryGetValue(id,out var actor) || !actor.IsAlive || actor.Sleeping || target != FrontOf(id)) return false;
        if (guards.ContainsKey(id)) return true;
        var bag = Actor(id).Inventory;
        if (!CanMove(id) || !bag.ShieldEquipped || bag.ShieldIntegrity == 0 || !world.IsAdjacent(id,target,true)) return false;
        guards[id] = target;
        return true;
    }
    public NpcIntent IntentFor(int id)
    {
        var actor = Actor(id);
        if (actor.Sleeping) return NpcIntent.Sleep;
        if (actor.ThreatId is int threat && world.Characters.ContainsKey(threat))
            return actor.Health <= 25 ? NpcIntent.Flee : NpcIntent.Defend;
        if (actor.Stamina < 10) return NpcIntent.Rest;
        if (actor.Inventory.MainHand is ItemKind.Axe or ItemKind.Pickaxe && actor.Inventory.MainIntegrity > 0 &&
            actor.Inventory.Weight < actor.Inventory.Capacity) return NpcIntent.Gather;
        return NpcIntent.Explore;
    }
    public void Tick(long tick)
    {
        // Most ticks contain no active actions; processing scales with actual work.
        if (actions.Count == 0) return;
        foreach (var id in actions.Keys.Order().ToArray())
        {
            if (!actions.TryGetValue(id,out var state)) continue;
            if (!Actor(id).IsAlive) { actions.Remove(id); continue; }
            if (!state.Resolved && tick >= state.Impact)
            {
                switch (state.Type)
                {
                    case ActorActivity.Attack: ResolveAttack(id,state.Target); break;
                    case ActorActivity.Extract: world.TryExtract(id,state.Target,Actor(id).Inventory); break;
                    case ActorActivity.Bandage:
                        if (Actor(id).Inventory.TryRemove(ItemKind.Bandage)) Actor(id).Heal(20);
                        break;
                    case ActorActivity.Equip:
                        if (state.Item == ItemKind.Shield && Actor(id).Inventory.ShieldEquipped) Actor(id).Inventory.UnequipShield();
                        else if (state.Item is ItemKind item) Actor(id).Inventory.TryEquip(item);
                        else Actor(id).Inventory.TryUnequip();
                        break;
                }
                if (!actions.ContainsKey(id)) continue;
                actions[id] = state with { Resolved = true };
            }
            if (tick >= state.End) actions.Remove(id);
        }
    }
    private void ResolveAttack(int id,GridPosition target)
    {
        if (!world.IsAdjacent(id,target,true)) return;
        var source = Actor(id);
        int? victimId = world.CharacterAt(target);
        if (victimId is not int victim)
        {
            if (world.IsBlocked(target) || world.TryGetTerrain(target,out var terrain) && terrain == TerrainType.Forest)
                source.Inventory.WearMain();
            return;
        }
        var defender = Actor(victim);
        if (source.Inventory.MainHand is not null && defender.Inventory.MainHand is not null &&
            defender.Inventory.MainIntegrity > 0 && actions.TryGetValue(victim,out var counter) &&
            counter.Type == ActorActivity.Attack && !counter.Resolved && counter.Target == world.Characters[id] &&
            counter.Impact == actions[id].Impact)
        {
            source.Inventory.WearMain(); defender.Inventory.WearMain();
            actions[victim] = counter with { Resolved = true };
            return;
        }
        if (guards.TryGetValue(victim,out var front) && front == world.Characters[id] &&
            defender.Inventory.ShieldIntegrity > 0 && defender.TrySpend(4))
        {
            defender.Inventory.WearShield();
            source.Inventory.WearMain();
            return;
        }
        if (guards.ContainsKey(victim)) guards.Remove(victim);
        int damage = source.Inventory.MainHand == ItemKind.Sword ? 20 : source.Inventory.MainHand is null ? 10 : 15;
        defender.Damage(damage);
        defender.ThreatId = id;
        source.Inventory.WearMain();
        // Any actual hit interrupts ongoing preparation, including treatment.
        actions.Remove(victim);
        if (!defender.IsAlive)
        {
            guards.Remove(victim);
            world.RemoveDead(victim,defender.Inventory);
            ActorDied?.Invoke(victim);
        }
    }
}
