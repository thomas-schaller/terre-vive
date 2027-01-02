using System.Text.Json;
using TerreVive.Application;
using TerreVive.Domain;
using Xunit;

namespace TerreVive.Application.Tests;

public class PersistenceTests
{
    [Fact]
    public void CellDisplayDoublesWithoutChangingLogicalGrid()
    {
        Assert.Equal(64,PrototypeTerrain.DisplaySize);
        var session = new PrototypeSession();
        session.Advance(.2,Direction.East);
        Assert.Equal(new GridPosition(9,8,0),session.World.Position);
    }

    [Fact]
    public void RestoredSimulationContinuesExactlyWithSameCommands()
    {
        var original = new PrototypeSession(12,seed:55);
        original.Advance(3.017,Direction.East);
        original.Gameplay.Actor(0).Damage(20);
        Assert.True(original.TryBandage());
        original.Advance(.4,null);
        var serialized = JsonSerializer.Serialize(original.Capture());
        var restored = PrototypeSession.Restore(JsonSerializer.Deserialize<SessionSnapshot>(serialized)!);
        Assert.Equal(serialized,JsonSerializer.Serialize(restored.Capture()));
        for(int i=0;i<600;i++)
        {
            original.Tick(null); restored.Tick(null);
        }
        Assert.Equal(JsonSerializer.Serialize(original.Capture()),JsonSerializer.Serialize(restored.Capture()));
    }

    [Fact]
    public void SavedPauseAndPartialTickDoNotAccumulateElapsedOfflineTime()
    {
        var session = new PrototypeSession();
        session.Advance(1.0/120,null);
        session.IsPaused = true;
        var restored = PrototypeSession.Restore(session.Capture());
        restored.Advance(60,null);
        Assert.Equal(0,restored.TickCount);
        restored.IsPaused = false;
        restored.Advance(1.0/120,null);
        Assert.Equal(1,restored.TickCount);
    }

    [Fact]
    public void ScenarioHasActiveCommunitiesAndPhysicalBuildings()
    {
        var session = new PrototypeSession(12);
        Assert.Equal(3,session.Communities.Active.Count());
        Assert.All(session.Communities.Active,c =>
        {
            Assert.NotEmpty(c.Members);
            Assert.Contains(c.LeaderId!.Value,c.Members);
            Assert.True(session.World.IsBlocked(c.Building));
        });
        Assert.Equal(12,session.Communities.Active.SelectMany(c=>c.Members).Distinct().Count());
    }
    [Fact]
    public void AutonomousMemberDeliversPhysicalWoodToItsCommunity()
    {
        var session = new PrototypeSession(12,seed:55);
        var candidate = session.Communities.Active.SelectMany(c=>c.Members.Select(id=>(Community:c,Id:id)))
            .First(pair=>Enum.GetValues<Direction>().Any(direction=>
                Pathfinder.Find(session.World,pair.Id,pair.Community.Building.Step(direction),512) is { Length: < 12 }));
        var bag=session.Gameplay.Actor(candidate.Id).Inventory;
        Assert.True(bag.TryAdd(ItemKind.Wood,3));
        Assert.Equal(NpcIntent.Deliver,session.NpcIntentFor(candidate.Id));
        for(int i=0;i<1800 && bag.Count(ItemKind.Wood)==3;i++) session.Tick(null);
        Assert.True(candidate.Community.Stock(ItemKind.Wood)>0);
        Assert.True(bag.Count(ItemKind.Wood)<3);
    }
}
