namespace TerreVive.Domain;
public readonly record struct GridPosition(int X,int Y,int Z);
public enum Direction { North, South, West, East }
public sealed class World {
 private readonly HashSet<GridPosition> obstacles;
 public int Width {get;}
 public int Height {get;}
 public GridPosition Position {get; private set;}
 public World(int width,int height,GridPosition start,IEnumerable<GridPosition>? blocked=null) {
  if(width<=0 || height<=0) throw new ArgumentOutOfRangeException(nameof(width));
  Width=width; Height=height; obstacles=new(blocked??Array.Empty<GridPosition>());
  if(!Contains(start)||IsBlocked(start)) throw new ArgumentException("Invalid start",nameof(start));
  Position=start;
 }
 public bool Contains(GridPosition p)=>p.Z==0 && p.X>=0 && p.X<Width && p.Y>=0 && p.Y<Height;
 public bool IsBlocked(GridPosition p)=>obstacles.Contains(p);
 public bool TryMove(Direction direction) {
  var p=direction switch {
   Direction.North=>Position with {Y=Position.Y-1},
   Direction.South=>Position with {Y=Position.Y+1},
   Direction.West=>Position with {X=Position.X-1},
   Direction.East=>Position with {X=Position.X+1},
   _=>throw new ArgumentOutOfRangeException(nameof(direction))
  };
  if(!Contains(p)||IsBlocked(p)) return false;
  Position=p; return true;
 }
}
