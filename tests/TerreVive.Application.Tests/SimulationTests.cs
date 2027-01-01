using TerreVive.Application;
using TerreVive.Domain;
using Xunit;

namespace TerreVive.Application.Tests;

public class SimulationTests
{
    [Fact]
    public void SystemsRunAtTheirOwnPeriodsInRegistrationOrder()
    {
        var scheduler = new TickScheduler();
        var calls = new List<string>();
        scheduler.Register(2, tick => calls.Add($"A{tick}"));
        scheduler.Register(3, tick => calls.Add($"B{tick}"));
        for (var i = 0; i < 6; i++) scheduler.Tick();
        Assert.Equal(new[] { "A2", "B3", "A4", "A6", "B6" }, calls);
    }

    [Fact]
    public void OneMinuteOfActiveTimeAdvancesOneVirtualHour()
    {
        var session = new PrototypeSession();
        for (var i = 0; i < 60; i++) session.Advance(1, null);
        Assert.Equal(3600L, session.TickCount);
        Assert.Equal("08:00:00", session.VirtualTime);
    }

    [Fact]
    public void PausedTimeDoesNotAccumulate()
    {
        var session = new PrototypeSession();
        session.Advance(1.0 / 120, null);
        session.IsPaused = true;
        session.Advance(120, Direction.East);
        session.Tick(Direction.East);
        Assert.Equal(0L, session.TickCount);
        session.IsPaused = false;
        session.Advance(1.0 / 120, null);
        Assert.Equal(1L, session.TickCount);
    }

    [Fact]
    public void FrameFrequencyDoesNotChangeSimulation()
    {
        var first = new PrototypeSession(npcCount: 10);
        var second = new PrototypeSession(npcCount: 10);
        for (var i = 0; i < 60; i++) first.Advance(1.0 / 30, null);
        for (var i = 0; i < 240; i++) second.Advance(1.0 / 120, null);
        Assert.Equal(120L, first.TickCount);
        Assert.Equal(first.TickCount, second.TickCount);
        Assert.Equal(first.World.Characters.OrderBy(pair => pair.Key).ToArray(),
            second.World.Characters.OrderBy(pair => pair.Key).ToArray());
    }

    [Theory]
    [InlineData(10)]
    [InlineData(50)]
    [InlineData(100)]
    [InlineData(500)]
    [InlineData(1000)]
    public void NpcsKeepUniquePositionsAndMoveWithoutPlayer(int count)
    {
        var session = new PrototypeSession(npcCount: count);
        var initial = session.World.Characters.ToDictionary();
        for (var i = 0; i < 120; i++) session.Tick(null);
        Assert.Equal(count + 1, session.World.Characters.Count);
        Assert.Equal(count + 1, session.World.Characters.Values.Distinct().Count());
        Assert.Equal(initial[0], session.World.Position);
        Assert.Contains(session.World.Characters, pair => pair.Key != 0 && pair.Value != initial[pair.Key]);
        Assert.All(session.World.Characters.Values, position =>
        {
            Assert.True(session.World.Contains(position));
            Assert.False(session.World.IsBlocked(position));
        });
    }
}
