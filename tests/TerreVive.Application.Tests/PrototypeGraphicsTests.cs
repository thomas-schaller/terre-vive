using TerreVive.Application;
using TerreVive.Domain;
using Xunit;

namespace TerreVive.Application.Tests;

public class PrototypeGraphicsTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(6 * 3600 + 3599, false)]
    [InlineData(7 * 3600, true)]
    [InlineData(19 * 3600 - 1, true)]
    [InlineData(19 * 3600, false)]
    public void DayPeriodRespectsValidatedHours(int seconds, bool expected) =>
        Assert.Equal(expected, Daylight.IsDay(seconds));

    [Fact]
    public void DaylightIsBrighterAtMiddayThanMidnight()
    {
        Assert.True(Daylight.Ambient(12 * 3600).Red > Daylight.Ambient(0).Red);
    }

    [Fact]
    public void MapAndInventoryPauseWithoutOverridingManualPause()
    {
        var session = new PrototypeSession();
        session.IsPaused = true;
        session.ToggleScreen(PrototypeScreen.Map);
        Assert.Equal(PrototypeScreen.Map, session.Screen);
        session.ToggleScreen(PrototypeScreen.Inventory);
        Assert.Equal(PrototypeScreen.Inventory, session.Screen);
        session.Advance(10, Direction.East);
        Assert.Equal(0, session.TickCount);
        session.ToggleScreen(PrototypeScreen.Inventory);
        Assert.Equal(PrototypeScreen.None, session.Screen);
        Assert.True(session.IsPaused);
        session.IsPaused = false;
        session.ToggleScreen(PrototypeScreen.Map);
        session.Advance(10, Direction.East);
        Assert.Equal(0, session.TickCount);
        session.CloseScreen();
        session.Advance(1, null);
        Assert.Equal(60, session.TickCount);
    }

    [Fact]
    public void MapRenderingNeverGeneratesCells()
    {
        var session = new PrototypeSession();
        var before = session.World.GeneratedCellCount;
        var pixels = PrototypeMap.Render(session.World);
        Assert.Equal(PrototypeMap.Size * PrototypeMap.Size * 4, pixels.Length);
        Assert.Equal(before, session.World.GeneratedCellCount);
    }

    [Fact]
    public void WalkAnimationChangesFrameAndDirection()
    {
        var session = new PrototypeSession();
        session.Tick(Direction.East);
        for (int i = 1; i < 12; i++) session.Tick(Direction.East);
        var initial = session.VisualAnimation(World.PlayerId);
        Assert.Equal(Direction.East, initial.Direction);
        for (int i = 0; i < 4; i++) session.Tick(null);
        Assert.NotEqual(initial.Frame, session.VisualAnimation(World.PlayerId).Frame);
        session.IsPaused = true;
        var stopped = session.VisualAnimation(World.PlayerId);
        session.Advance(10, null);
        Assert.Equal(stopped, session.VisualAnimation(World.PlayerId));
    }
}
