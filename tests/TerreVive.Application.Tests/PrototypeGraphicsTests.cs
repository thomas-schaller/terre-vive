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
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(null)]
    public void FactionTintDoesNotChangeWithSleepOrThreat(int? faction)
    {
        var awake = CharacterVisual.For(false,faction,false,false);
        var asleep = CharacterVisual.For(false,faction,true,false);
        var threatened = CharacterVisual.For(false,faction,false,true);
        Assert.Equal(awake.Tint,asleep.Tint);
        Assert.Equal(awake.Tint,threatened.Tint);
        Assert.Equal(awake.Tint.Multiply(Daylight.Ambient(0)),asleep.Tint.Multiply(Daylight.Ambient(0)));
        Assert.False(awake.Sleeping);
        Assert.True(asleep.Sleeping);
        Assert.True(threatened.ThreatMarker);
        Assert.False(asleep.ThreatMarker);
    }

    [Fact]
    public void SleepingSpriteIsHorizontalAndDistinctFromStandingAndWalking()
    {
        var sleeping = PrototypeSprite.CreateSleepingRgba();
        Assert.Equal(PrototypeSprite.Size*PrototypeSprite.Size*4,sleeping.Length);
        var opaque = Enumerable.Range(0,PrototypeSprite.Size*PrototypeSprite.Size)
            .Where(i=>sleeping[i*4+3]!=0).ToArray();
        int width=opaque.Max(i=>i%PrototypeSprite.Size)-opaque.Min(i=>i%PrototypeSprite.Size)+1;
        int height=opaque.Max(i=>i/PrototypeSprite.Size)-opaque.Min(i=>i/PrototypeSprite.Size)+1;
        Assert.True(width>height);
        foreach (var direction in Enum.GetValues<Direction>())
            Assert.False(sleeping.SequenceEqual(PrototypeSprite.CreateRgba(direction,0)));
    }

    [Fact]
    public void SleepIndicatorAddsLettersAndRepeatsWithoutChangingGameState()
    {
        Assert.Equal(0,SleepIndicator.FrameAt(0,0));
        Assert.Equal(1,SleepIndicator.FrameAt(30,0));
        Assert.Equal(2,SleepIndicator.FrameAt(60,0));
        Assert.Equal(0,SleepIndicator.FrameAt(90,0));
        Assert.Equal(1,SleepIndicator.FrameAt(0,1));
        var frames=Enumerable.Range(0,SleepIndicator.FrameCount).Select(SleepIndicator.CreateRgba).ToArray();
        int White(byte[] bytes)=>Enumerable.Range(0,bytes.Length/4).Count(i=>bytes[i*4]==255 && bytes[i*4+3]==255);
        Assert.True(White(frames[0])>0);
        Assert.True(White(frames[0])<White(frames[1]));
        Assert.True(White(frames[1])<White(frames[2]));
        Assert.All(frames,bytes=>Assert.Equal(SleepIndicator.Width*SleepIndicator.Height*4,bytes.Length));
    }

    [Fact]
    public void EquipmentAndFacingSpritesAreDistinct()
    {
        var items=new[]{ItemKind.Axe,ItemKind.Pickaxe,ItemKind.Sword,ItemKind.Shield};
        var masks=items.Select(EquipmentSprite.CreateRgba).ToArray();
        Assert.Equal(4,masks.Select(Convert.ToHexString).Distinct().Count());
        Assert.All(masks,mask=>{
            Assert.Equal(EquipmentSprite.Size*EquipmentSprite.Size*4,mask.Length);
            Assert.Contains((byte)0,mask);
        });
        var poses=Enum.GetValues<Facing>().Select(f=>PrototypeSprite.CreateRgba(f,0)).ToArray();
        Assert.Equal(8,poses.Select(Convert.ToHexString).Distinct().Count());
    }
}
