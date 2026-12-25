using Xunit;
using TerreVive.Domain;
namespace TerreVive.Domain.Tests;
public class WorldTests {
 [Theory]
 [InlineData(Direction.North,1,0)]
 [InlineData(Direction.South,1,2)]
 [InlineData(Direction.West,0,1)]
 [InlineData(Direction.East,2,1)]
 public void MovesCardinally(Direction direction,int x,int y) {
  var world=new World(3,3,new(1,1,0));
  Assert.Equal(new GridPosition(1,1,0),world.Position);
  Assert.True(world.TryMove(direction));
  Assert.Equal(new GridPosition(x,y,0),world.Position);
 }
 [Fact] public void ObstaclePreventsMovement() {
  var world=new World(3,3,new(1,1,0),new[]{new GridPosition(2,1,0)});
  Assert.False(world.TryMove(Direction.East));
  Assert.Equal(new GridPosition(1,1,0),world.Position);
 }
 [Fact] public void BoundaryPreventsMovement() {
  var world=new World(3,3,new(0,0,0));
  Assert.False(world.TryMove(Direction.North));
 }
 [Fact] public void PreviousCellCanBeEnteredAgain() {
  var world=new World(3,3,new(1,1,0));
  Assert.True(world.TryMove(Direction.East));
  Assert.True(world.TryMove(Direction.West));
 }
}
