using TerreVive.Domain;
using Xunit;

namespace TerreVive.Domain.Tests;

public class TerrainGenerationTests
{
    [Fact]
    public void GeneratedNeighboursInfluenceWeightsIncludingDiagonalsButNotOtherLevels()
    {
        var map = new TerrainMap(42, new TerrainGenerationSettings(1, 0, 0, 0, 10));
        var target = new GridPosition(0, 0, 0);
        map.Ensure(new(-1, -1, 0));
        Assert.Equal(11, map.WeightsAt(target)[(int)TerrainType.Grass]);
        Assert.Equal(1, map.WeightsAt(new(0, 0, 1))[(int)TerrainType.Grass]);
    }

    [Fact]
    public void RepeatedGenerationDoesNotChangeExistingCells()
    {
        var map = new TerrainMap(42);
        var position = new GridPosition(-4, 8, 0);
        var original = map.Ensure(position);
        map.Ensure(new(-5, 8, 0));
        Assert.Equal(original, map.Ensure(position));
        Assert.Equal(2, map.Count);
    }

    [Fact]
    public void SameSeedAndOrderGiveSameTerrain()
    {
        var a = new TerrainMap(91);
        var b = new TerrainMap(91);
        for (int y = -10; y < 10; y++)
        for (int x = -10; x < 10; x++)
            Assert.Equal(a.Ensure(new(x, y, 0)), b.Ensure(new(x, y, 0)));
    }

    [Fact]
    public void PlayerCanExploreBeyondInitialBoundsAndReadsDoNotGenerate()
    {
        var world = new World(new GridPosition(0, 0, 0), 42, 4, 2,
            new TerrainGenerationSettings(1, 0, 0, 0, 0));
        var initial = world.GeneratedCellCount;
        Assert.False(world.TryGetTerrain(new(-30, 0, 0), out _));
        Assert.Equal(initial, world.GeneratedCellCount);
        for (int i = 0; i < 10; i++) Assert.True(world.TryMove(Direction.West));
        Assert.Equal(new GridPosition(-10, 0, 0), world.Position);
        Assert.True(world.GeneratedCellCount > initial);
        Assert.True(world.TryGetTerrain(new(-12, 0, 0), out _));
        Assert.False(world.Contains(new(0, 0, 1)));
    }

    [Theory]
    [InlineData(TerrainType.Rock)]
    [InlineData(TerrainType.Water)]
    public void BlockingTerrainPreventsLeavingStartingClearing(TerrainType terrain)
    {
        var settings = terrain == TerrainType.Rock
            ? new TerrainGenerationSettings(0, 0, 1, 0, 0)
            : new TerrainGenerationSettings(0, 0, 0, 1, 0);
        var world = new World(new GridPosition(0, 0, 0), 42, 4, 3, settings);
        Assert.True(world.TryMove(Direction.East));
        Assert.True(world.TryMove(Direction.East));
        Assert.False(world.TryMove(Direction.East));
        Assert.True(world.TryGetTerrain(new(3, 0, 0), out var type));
        Assert.Equal(terrain, type);
        Assert.Equal(new GridPosition(2, 0, 0), world.Position);
    }

    [Fact]
    public void PathfinderBudgetAllowsExactlyOneExpansion()
    {
        var world = new World(3, 3, new(0, 0, 0));
        Assert.Equal(new[] { Direction.East }, Pathfinder.Find(world, World.PlayerId, new(1, 0, 0), 1));
        Assert.Null(Pathfinder.Find(world, World.PlayerId, new(2, 0, 0), 1));
    }

    [Fact]
    public void NpcMovementGeneratesNewCellsWithoutPlayerMovement()
    {
        var world = new World(new GridPosition(0, 0, 0), 42, 4, 2,
            new TerrainGenerationSettings(1, 0, 0, 0, 0));
        Assert.True(world.TryAddNpc(1, new(3, 3, 0)));
        var initial = world.GeneratedCellCount;
        Assert.True(world.TryMove(1, Direction.East));
        Assert.True(world.GeneratedCellCount > initial);
        Assert.Equal(new GridPosition(0, 0, 0), world.Position);
    }
}
