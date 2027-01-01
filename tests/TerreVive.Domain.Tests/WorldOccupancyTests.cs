using TerreVive.Domain;
using Xunit;

namespace TerreVive.Domain.Tests;

public class WorldOccupancyTests
{
    [Fact]
    public void PlayerAndNpcUseTheSameExclusiveOccupationRule()
    {
        var world = new World(4, 4, new(1, 1, 0));
        Assert.True(world.TryAddNpc(1, new(2, 1, 0)));
        Assert.False(world.TryAddNpc(2, new(2, 1, 0)));
        Assert.False(world.TryAddNpc(2, world.Position));
        Assert.False(world.TryMove(Direction.East));
        Assert.False(world.TryMove(1, Direction.West));
        Assert.True(world.TryMove(1, Direction.East));
        Assert.True(world.TryMove(Direction.East));
        Assert.Equal(new GridPosition(2, 1, 0), world.Position);
    }

    [Fact]
    public void PathAroundObstacleUsesCardinalMoves()
    {
        var world = new World(5, 5, new(0, 0, 0), [new(2, 1, 0)]);
        Assert.True(world.TryAddNpc(1, new(1, 1, 0)));
        var path = Pathfinder.Find(world, 1, new(3, 1, 0));
        Assert.NotNull(path);
        Assert.Equal(4, path.Length);
        foreach (var direction in path)
            Assert.True(world.TryMove(1, direction));
        Assert.Equal(new GridPosition(3, 1, 0), world.Characters[1]);
    }

    [Fact]
    public void UnreachableDestinationReturnsNoPath()
    {
        var world = new World(3, 3, new(0, 0, 0), [new(1, 0, 0), new(1, 1, 0), new(1, 2, 0)]);
        Assert.Null(Pathfinder.Find(world, 0, new(2, 0, 0)));
    }
}
