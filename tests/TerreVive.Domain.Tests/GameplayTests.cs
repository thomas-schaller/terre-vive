using TerreVive.Domain;
using Xunit;

namespace TerreVive.Domain.Tests;

public class GameplayTests
{
    [Fact]
    public void HealthDoesNotRegenerateAndStaminaIsBounded()
    {
        var actor = new ActorState(false, false);
        actor.Damage(35);
        Assert.True(actor.TrySpend(80));
        Assert.False(actor.TrySpend(21));
        actor.Recover(200);
        Assert.Equal(65, actor.Health);
        Assert.Equal(100, actor.Stamina);
        Assert.Equal(20, actor.Inventory.Capacity);
    }

    [Fact]
    public void OnlyNpcsNeedSleepAndChronotypeMatters()
    {
        var day = new ActorState(true, false);
        var night = new ActorState(true, true);
        var player = new ActorState(false, false);
        for (int i = 0; i < 80; i++)
        {
            day.UpdateEnergy(false);
            night.UpdateEnergy(false);
            player.UpdateEnergy(false);
        }
        Assert.True(day.Sleeping);
        Assert.False(night.Sleeping);
        Assert.Equal(100, player.Energy);
        Assert.False(player.Sleeping);
        for (int i = 0; i < 50 && day.Sleeping; i++) day.UpdateEnergy(false);
        Assert.False(day.Sleeping);
    }

    [Fact]
    public void InventoryCapacityAndEquipmentArePhysical()
    {
        var bag = new Inventory(5);
        Assert.True(bag.TryAdd(ItemKind.Axe));
        Assert.True(bag.TryEquip(ItemKind.Axe));
        Assert.Equal(2, bag.Weight);
        Assert.False(bag.TryAdd(ItemKind.Stone, 2));
        Assert.True(bag.TryAdd(ItemKind.Wood, 3));
        Assert.Equal(5, bag.Weight);
        Assert.False(bag.TryRemove(ItemKind.Axe));
        Assert.True(bag.TryUnequip());
        Assert.True(bag.TryRemove(ItemKind.Axe));
    }

    [Fact]
    public void ExtractionRequiresCorrectToolAndTransitionsTerrainOnlyOnce()
    {
        var world = new World(new GridPosition(8, 8, 0), 42,
            settings: new TerrainGenerationSettings(0, 100, 0, 0, 0));
        var target = new GridPosition(11, 8, 0);
        Assert.True(world.TryMove(Direction.East));
        Assert.True(world.TryMove(Direction.East));
        var actor = new ActorState(false,false);
        Assert.False(world.CanExtract(0, target, actor.Inventory.MainHand));
        Assert.True(actor.Inventory.TryAdd(ItemKind.Axe));
        Assert.True(actor.Inventory.TryEquip(ItemKind.Axe));
        Assert.True(world.CanExtract(0,target,actor.Inventory.MainHand));
        Assert.True(world.TryExtract(0,target,actor.Inventory));
        Assert.Equal(1, actor.Inventory.Count(ItemKind.Wood));
        Assert.False(world.TryExtract(0,target,actor.Inventory));
        Assert.True(world.TryGetTerrain(target,out var terrain));
        Assert.Equal(TerrainType.Grass,terrain);
    }

    [Fact]
    public void GroundTransferDoesNotDuplicateAndDoesNotBlockMovement()
    {
        var world = new World(5,5,new(2,2,0));
        var bag = new Inventory(5);
        Assert.True(bag.TryAdd(ItemKind.Wood,2));
        Assert.True(world.TryDrop(0,bag,ItemKind.Wood));
        Assert.Equal(1,bag.Count(ItemKind.Wood));
        Assert.True(world.TryMove(Direction.East));
        Assert.True(world.IsFree(new(2,2,0)));
        Assert.True(world.TryMove(Direction.West));
        Assert.True(world.TryPickup(0,bag));
        Assert.Equal(2,bag.Count(ItemKind.Wood));
        Assert.False(world.TryPickup(0,bag));
    }

    [Fact]
    public void AttackHasWindupRecoveryAndDeterministicDamage()
    {
        var world = new World(5,5,new(2,2,0));
        Assert.True(world.TryAddNpc(1,new(3,3,0)));
        var rules = new Gameplay(world);
        Assert.True(rules.TryOrient(0,Facing.SouthEast));
        Assert.True(rules.TryAttack(0,new(3,3,0),0));
        Assert.False(rules.CanMove(0));
        rules.Tick(5);
        Assert.Equal(100,rules.Actor(1).Health);
        rules.Tick(6);
        Assert.Equal(90,rules.Actor(1).Health);
        rules.Tick(12);
        Assert.Equal(90,rules.Actor(1).Health);
        Assert.True(rules.CanMove(0));
    }

    [Fact]
    public void LethalDamageLeavesLootAndFreesCell()
    {
        var world = new World(5,5,new(2,2,0));
        Assert.True(world.TryAddNpc(1,new(3,2,0)));
        var rules = new Gameplay(world);
        rules.Actor(1).Damage(90);
        Assert.True(rules.Actor(1).Inventory.TryAdd(ItemKind.Stone));
        Assert.True(rules.TryOrient(0,Facing.East));
        Assert.True(rules.TryAttack(0,new(3,2,0),0));
        rules.Tick(6);
        Assert.False(world.Characters.ContainsKey(1));
        Assert.True(world.IsFree(new(3,2,0)));
        Assert.True(world.TryMove(Direction.East));
        Assert.True(world.TryPickup(0,rules.Actor(0).Inventory));
        Assert.Equal(1,rules.Actor(0).Inventory.Count(ItemKind.Stone));
    }
    [Fact]
    public void WornToolPreservesIntegrityWhenDroppedAndPickedUp()
    {
        var world = new World(5,5,new(2,2,0));
        var bag = new Inventory(10);
        Assert.True(bag.TryAdd(ItemKind.Axe));
        Assert.True(bag.TryEquip(ItemKind.Axe));
        bag.WearMain();
        Assert.True(bag.TryUnequip());
        Assert.True(world.TryDrop(0,bag,ItemKind.Axe));
        Assert.True(world.TryPickup(0,bag));
        Assert.True(bag.TryEquip(ItemKind.Axe));
        Assert.Equal(99,bag.MainIntegrity);
    }

    [Fact]
    public void DirectionalShieldBlocksAndConsumesIntegrity()
    {
        var world = new World(5,5,new(2,2,0));
        world.TryAddNpc(1,new(3,2,0));
        var rules = new Gameplay(world);
        var bag = rules.Actor(1).Inventory;
        bag.TryAdd(ItemKind.Shield);
        bag.TryEquip(ItemKind.Shield);
        Assert.True(rules.TryOrient(1,Facing.West));
        Assert.True(rules.SetGuard(1,new(2,2,0),true));
        Assert.True(rules.TryOrient(0,Facing.East));
        Assert.True(rules.TryAttack(0,new(3,2,0),0));
        rules.Tick(6);
        Assert.Equal(100,rules.Actor(1).Health);
        Assert.Equal(99,bag.ShieldIntegrity);
    }

    [Fact]
    public void OpposingSimultaneousWeaponStrikesParry()
    {
        var world = new World(5,5,new(2,2,0));
        world.TryAddNpc(1,new(3,2,0));
        var rules = new Gameplay(world);
        foreach (int id in new[]{0,1})
        {
            var bag = rules.Actor(id).Inventory;
            bag.TryAdd(ItemKind.Sword); bag.TryEquip(ItemKind.Sword);
        }
        Assert.True(rules.TryOrient(0,Facing.East));
        Assert.True(rules.TryAttack(0,new(3,2,0),0));
        Assert.True(rules.TryOrient(1,Facing.West));
        Assert.True(rules.TryAttack(1,new(2,2,0),0));
        rules.Tick(6);
        Assert.Equal(100,rules.Actor(0).Health);
        Assert.Equal(100,rules.Actor(1).Health);
        Assert.Equal(99,rules.Actor(0).Inventory.MainIntegrity);
        Assert.Equal(99,rules.Actor(1).Inventory.MainIntegrity);
    }
    [Fact]
    public void ExtractionAndEquipmentRequireSimulationTime()
    {
        var world = new World(new GridPosition(8,8,0),42,settings:new TerrainGenerationSettings(0,100,0,0,0));
        world.TryMove(Direction.East); world.TryMove(Direction.East);
        var rules = new Gameplay(world);
        var bag = rules.Actor(0).Inventory;
        bag.TryAdd(ItemKind.Axe);
        Assert.True(rules.TryEquip(0,ItemKind.Axe,0));
        Assert.False(rules.TryExtract(0,new(11,8,0),0));
        rules.Tick(29);
        Assert.Null(bag.MainHand);
        rules.Tick(30);
        Assert.True(rules.TryOrient(0,Facing.East));
        Assert.True(rules.TryExtract(0,new(11,8,0),30));
        rules.Tick(89);
        Assert.Equal(0,bag.Count(ItemKind.Wood));
        rules.Tick(90);
        Assert.Equal(1,bag.Count(ItemKind.Wood));
        Assert.True(rules.CanMove(0));
    }

    [Fact]
    public void MovingOutOfTargetBeforeImpactAvoidsDamage()
    {
        var world = new World(5,5,new(2,2,0));
        world.TryAddNpc(1,new(3,2,0));
        var rules = new Gameplay(world);
        Assert.True(rules.TryOrient(0,Facing.East));
        Assert.True(rules.TryAttack(0,new(3,2,0),0));
        Assert.True(world.TryMove(1,Direction.East));
        rules.Tick(6);
        Assert.Equal(100,rules.Actor(1).Health);
    }

    [Fact]
    public void BandageUsesAnItemOnlyAfterTreatmentCompletes()
    {
        var world = new World(5,5,new(2,2,0));
        var rules = new Gameplay(world);
        var actor = rules.Actor(0);
        actor.Damage(50); actor.Inventory.TryAdd(ItemKind.Bandage);
        Assert.True(rules.TryBandage(0,0));
        rules.Tick(119);
        Assert.Equal(50,actor.Health);
        rules.Tick(120);
        Assert.Equal(70,actor.Health);
        Assert.Equal(0,actor.Inventory.Count(ItemKind.Bandage));
    }
    [Fact]
    public void WoundedNpcPrioritisesFleeingOverRetaliation()
    {
        var world = new World(5,5,new(2,2,0));
        world.TryAddNpc(1,new(3,2,0));
        var rules = new Gameplay(world);
        var actor = rules.Actor(1);
        actor.ThreatId = 0;
        Assert.Equal(NpcIntent.Defend,rules.IntentFor(1));
        actor.Damage(75);
        Assert.Equal(NpcIntent.Flee,rules.IntentFor(1));
    }

    [Theory]
    [InlineData(Facing.North, 2, 1)]
    [InlineData(Facing.East, 3, 2)]
    [InlineData(Facing.South, 2, 3)]
    [InlineData(Facing.West, 1, 2)]
    [InlineData(Facing.NorthEast, 3, 1)]
    public void AttackAndShieldUseFacing(Facing facing,int x,int y)
    {
        var world=new World(5,5,new(2,2,0));
        Assert.True(world.TryAddNpc(1,new(x,y,0)));
        var game=new Gameplay(world);
        var bag=game.Actor(0).Inventory;
        bag.TryAdd(ItemKind.Shield); bag.TryEquip(ItemKind.Shield);
        Assert.True(game.SetGuard(0,true));
        Assert.True(game.TryOrient(0,facing));
        Assert.False(game.CanMove(0));
        Assert.Equal(new GridPosition(x,y,0),game.FrontOf(0));
        Assert.True(game.TryOrient(1,FacingExtensions.FromOffset(2-x,2-y)));
        Assert.True(game.TryAttack(1,0));
        game.Tick(6);
        Assert.Equal(100,game.Actor(0).Health);
        Assert.Equal(99,bag.ShieldIntegrity);
    }

    [Fact]
    public void AttackCannotTargetSideAndShieldDoesNotProtectFromBehind()
    {
        var world=new World(5,5,new(2,2,0));
        world.TryAddNpc(1,new(2,1,0));
        var game=new Gameplay(world);
        Assert.False(game.TryAttack(0,new(2,1,0),0));
        var bag=game.Actor(0).Inventory;
        bag.TryAdd(ItemKind.Shield); bag.TryEquip(ItemKind.Shield);
        Assert.True(game.SetGuard(0,true));
        Assert.True(game.TryAttack(1,0));
        game.Tick(6);
        Assert.Equal(90,game.Actor(0).Health);
        Assert.Equal(100,bag.ShieldIntegrity);
    }

    [Fact]
    public void OrientationSurvivesSavingAndCannotChangeDuringAttack()
    {
        var world=new World(5,5,new(2,2,0));
        var game=new Gameplay(world);
        Assert.True(game.TryOrient(0,Facing.NorthWest));
        Assert.True(game.TryAttack(0,0));
        Assert.False(game.TryOrient(0,Facing.East));
        var restored=Gameplay.Restore(world,game.Capture());
        Assert.Equal(Facing.NorthWest,restored.Actor(0).Facing);
        Assert.Equal(new GridPosition(1,1,0),restored.ActionTarget(0));
    }

    [Fact]
    public void LegacyGuardRestoresFacingFromItsFrontCell()
    {
        var world=new World(5,5,new(2,2,0));
        var game=new Gameplay(world);
        var bag=game.Actor(0).Inventory;
        bag.TryAdd(ItemKind.Shield); bag.TryEquip(ItemKind.Shield);
        game.TryOrient(0,Facing.West);
        Assert.True(game.SetGuard(0,true));
        var snapshot=game.Capture();
        snapshot=snapshot with { Actors=snapshot.Actors.Select(a=>a with { Facing=null }).ToArray() };
        var restored=Gameplay.Restore(world,snapshot);
        Assert.Equal(Facing.West,restored.Actor(0).Facing);
        Assert.True(restored.IsGuarding(0));
    }
}
