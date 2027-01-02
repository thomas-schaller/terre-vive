using TerreVive.Domain;
using Xunit;

namespace TerreVive.Domain.Tests;

public class CommunityTests
{
    [Fact]
    public void StockIsPhysicalAndDepositRequiresMembershipAndProximity()
    {
        var world = new World(12,12,new(0,0,0));
        Assert.True(world.TryAddNpc(1,new(2,2,0)));
        Assert.True(world.TryAddNpc(2,new(8,8,0)));
        var game = new Gameplay(world);
        var system = new CommunitySystem(world,game);
        Assert.True(system.TryCreate(1,10,CommunityKind.Village,new(3,2,0),new[]{1,2}));
        var first = game.Actor(1).Inventory;
        first.TryAdd(ItemKind.Wood,2);
        game.Actor(2).Inventory.TryAdd(ItemKind.Wood);
        Assert.False(system.TryDeposit(2,ItemKind.Wood));
        Assert.False(system.TryDeposit(0,ItemKind.Wood));
        Assert.True(system.TryDeposit(1,ItemKind.Wood));
        Assert.Equal(1,first.Count(ItemKind.Wood));
        Assert.Equal(1,system.Active.Single().Stock(ItemKind.Wood));
        Assert.False(world.IsFree(new(3,2,0)));
    }

    [Fact]
    public void LeaderSuccessionAndAbandonmentPreserveBuilding()
    {
        var world = new World(12,12,new(0,0,0));
        world.TryAddNpc(1,new(2,2,0)); world.TryAddNpc(2,new(4,2,0));
        var game = new Gameplay(world);
        var system = new CommunitySystem(world,game);
        Assert.True(system.TryCreate(1,10,CommunityKind.Camp,new(3,2,0),new[]{1,2}));
        game.Actor(1).Damage(100); world.RemoveDead(1,game.Actor(1).Inventory);
        system.Refresh();
        Assert.Equal(2,system.Active.Single().LeaderId);
        game.Actor(2).Damage(100); world.RemoveDead(2,game.Actor(2).Inventory);
        system.Refresh();
        Assert.Empty(system.Active);
        Assert.Empty(system.Factions);
        Assert.True(world.IsBlocked(new(3,2,0)));
    }

    [Fact]
    public void CommunityMembershipAndBuildingCannotBeDuplicated()
    {
        var world = new World(12,12,new(0,0,0));
        world.TryAddNpc(1,new(2,2,0)); world.TryAddNpc(2,new(4,2,0));
        var game = new Gameplay(world);
        var system = new CommunitySystem(world,game);
        Assert.True(system.TryCreate(1,10,CommunityKind.Village,new(3,2,0),new[]{1}));
        Assert.False(system.TryCreate(2,10,CommunityKind.Camp,new(5,2,0),new[]{1,2}));
        Assert.False(system.TryCreate(2,11,CommunityKind.Camp,new(3,2,0),new[]{2}));
        Assert.True(system.TryCreate(2,10,CommunityKind.Camp,new(5,2,0),new[]{2}));
        Assert.Single(system.Factions);
        Assert.Equal(2,system.Active.Count());
    }
}
