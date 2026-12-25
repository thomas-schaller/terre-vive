using Xunit;
using TerreVive.Application;
using TerreVive.Domain;
namespace TerreVive.Application.Tests;
public class PrototypeSessionTests {
 [Fact] public void MovementOccursAtFixedTickIntervals() {
  var session=new PrototypeSession();
  var start=session.World.Position;
  for(int i=0;i<11;i++) session.Tick(Direction.East);
  Assert.Equal(start,session.World.Position);
  session.Tick(Direction.East);
  Assert.Equal(start with {X=start.X+1},session.World.Position);
  Assert.Equal(12L,session.TickCount);
 }
}
