using TerreVive.Application;
using Xunit;

namespace TerreVive.Application.Tests;

public class BenchmarkTests
{
    [Fact]
    public void PercentilesUseNearestRankAndDoNotModifyInput()
    {
        double[] values = [10, 1, 2, 4, 3];
        var stats = BenchmarkStatistics.From(values);
        Assert.Equal(5, stats.Count);
        Assert.Equal(4, stats.MeanMilliseconds);
        Assert.Equal(3, stats.P50Milliseconds);
        Assert.Equal(10, stats.P95Milliseconds);
        Assert.Equal(10, stats.P99Milliseconds);
        Assert.Equal(10, stats.MaxMilliseconds);
        Assert.Equal(new double[] { 10, 1, 2, 4, 3 }, values);
    }

    [Fact]
    public void EmptySeriesHasNoLatencyRatherThanZero()
    {
        var stats = BenchmarkStatistics.From([]);
        Assert.Equal(0, stats.Count);
        Assert.Null(stats.MeanMilliseconds);
        Assert.Null(stats.P95Milliseconds);
    }

    [Theory]
    [InlineData(5000, 224)]
    [InlineData(10000, 320)]
    public void LargeScenariosSpawnEveryNpcAndRetainExclusiveOccupancy(int npcCount, int size)
    {
        var session = new PrototypeSession(npcCount);
        Assert.Equal(size, session.World.Width);
        Assert.Equal(npcCount + 1, session.World.Characters.Count);
        for (int i = 0; i < 30; i++) session.Tick(null);
        Assert.Equal(npcCount + 1, session.World.Characters.Values.Distinct().Count());
        Assert.Equal(30, session.TickCount);
    }

    [Fact]
    public void SameSeedAndTickCountGiveSamePositionSignature()
    {
        var first = new PrototypeSession(100, 42);
        var second = new PrototypeSession(100, 42);
        for (int i = 0; i < 60; i++) { first.Tick(null); second.Tick(null); }
        Assert.Equal(BenchmarkRecorder.PositionSignature(first), BenchmarkRecorder.PositionSignature(second));
        Assert.Equal(first.World.GeneratedCellCount, second.World.GeneratedCellCount);
    }
}
