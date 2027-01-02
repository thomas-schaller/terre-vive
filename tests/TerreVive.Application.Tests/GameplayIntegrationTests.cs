using TerreVive.Application;
using TerreVive.Domain;
using Xunit;

namespace TerreVive.Application.Tests;

public class GameplayIntegrationTests
{
    [Fact]
    public void RunningConsumesStaminaAndPauseFreezesIt()
    {
        var session = new PrototypeSession();
        session.IsRunning = true;
        session.Advance(0.2,Direction.East);
        var stamina = session.Gameplay.Actor(0).Stamina;
        Assert.True(stamina < 100);
        session.IsPaused = true;
        session.Advance(10,null);
        Assert.Equal(stamina,session.Gameplay.Actor(0).Stamina);
    }

    [Fact]
    public void InventoryActionsAffectTheRealInventory()
    {
        var session = new PrototypeSession();
        var bag = session.Gameplay.Actor(0).Inventory;
        Assert.True(bag.TryAdd(ItemKind.Wood));
        session.ToggleScreen(PrototypeScreen.Inventory);
        Assert.True(session.TryDrop(ItemKind.Wood));
        Assert.Equal(0,bag.Count(ItemKind.Wood));
        session.CloseScreen();
        Assert.True(session.TryPickup());
        Assert.Equal(1,bag.Count(ItemKind.Wood));
    }

    [Fact]
    public void NpcRespondsToAttackUsingSameCombatRules()
    {
        var session = new PrototypeSession(1);
        var npc = session.Gameplay.Actor(1);
        Assert.False(npc.Sleeping);
        npc.ThreatId = 0;
        Assert.Equal(NpcIntent.Defend,session.Gameplay.IntentFor(1));
        npc.ThreatId = null;
        Assert.Equal(NpcIntent.Explore,session.Gameplay.IntentFor(1));
    }

    [Fact]
    public void TurningInPlaceDoesNotMoveOrSpendStamina()
    {
        var session=new PrototypeSession();
        var before=session.World.Position;
        Assert.True(session.TryOrient(Facing.NorthEast));
        session.Advance(0.5,null);
        Assert.Equal(before,session.World.Position);
        Assert.Equal(Facing.NorthEast,session.Gameplay.Actor(0).Facing);
        Assert.Equal(100,session.Gameplay.Actor(0).Stamina);
        Assert.True(session.TryAttack());
        Assert.Equal(new GridPosition(before.X+1,before.Y-1,before.Z),session.Gameplay.ActionTarget(0));
    }
}
