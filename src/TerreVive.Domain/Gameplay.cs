namespace TerreVive.Domain;

public enum NpcIntent { Explore, Sleep, Defend, Gather, Rest, Flee }
public enum ActorActivity { Attack, Extract, Bandage, Equip }

public sealed class Gameplay
{
    private readonly World world;
    private readonly Dictionary<int,ActorState> actors = new();
    private readonly Dictionary<int,ActionState> actions = new();
    private readonly Dictionary<int,GridPosition> guards = new();
    private sealed record ActionState(ActorActivity Type, GridPosition Target, long Impact, long End, ItemKind? Item = null, bool Resolved = false);
    public Gameplay(World world)
    {
        this.world = world;
        foreach (var id in world.Characters.Keys) actors.Add(id,new(id != 0,id % 2 == 0));
    }
    public ActorState Actor(int id) => actors[id];
    public bool IsBusy(int id) => actions.ContainsKey(id);
    public bool CanMove(int id) => actors.TryGetValue(id,out var actor) && actor.IsAlive && !actor.Sleeping &&
        !actions.ContainsKey(id) && !guards.ContainsKey(id);
    public ActorActivity? CurrentActivity(int id) => actions.TryGetValue(id,out var state) ? state.Type : null;
    public bool IsGuarding(int id) => guards.ContainsKey(id);
    public GridPosition? ActionTarget(int id) => actions.TryGetValue(id,out var state) ? state.Target : null;
    public bool TryAttack(int id, GridPosition target, long tick)
    {
        if (!CanMove(id) || !world.IsAdjacent(id,target,true)) return false;
        var actor = Actor(id);
        if (actor.Inventory.MainHand is not null && actor.Inventory.MainIntegrity == 0) return false;
        if (!actor.TrySpend(8)) return false;
        actions[id] = new(ActorActivity.Attack,target,tick+6,tick+12);
        return true;
    }
    public bool TryExtract(int id,GridPosition target,long tick)
    {
        if (!CanMove(id)) return false;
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
        }
    }
}
