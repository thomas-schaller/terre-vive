using TerreVive.Domain;
namespace TerreVive.Application;
public sealed class PrototypeSession {
 public const int TicksPerSecond=60;
 public const int MovePeriod=12;
 public World World {get;}=new(32,32,new(8,8,0),
  Enumerable.Range(4,20).Where(y=>y!=10 && y!=17).Select(y=>new GridPosition(15,y,0))
  .Concat(Enumerable.Range(3,9).Select(x=>new GridPosition(x,12,0))));
 public long TickCount {get;private set;}
 public void Tick(Direction? direction) {
  TickCount++;
  if(TickCount%MovePeriod==0 && direction is Direction d) World.TryMove(d);
 }
}
