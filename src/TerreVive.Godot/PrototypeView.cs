using Godot;
using TerreVive.Application;
using TerreVive.Domain;
namespace TerreVive.Godot;
public partial class PrototypeView : Node2D {
 private readonly PrototypeSession session=new();
 private Camera2D camera=null!;
 private Vector2 visual;
 public override void _Ready(){
  visual=Center(session.World.Position);
  camera=new Camera2D {Position=visual};
  AddChild(camera); camera.MakeCurrent();
 }
 private static Vector2 Center(GridPosition p)=>new(p.X*32+16,p.Y*32+16);
 public override void _PhysicsProcess(double delta){
  Direction? d=Input.IsPhysicalKeyPressed(Key.Up)?Direction.North:
   Input.IsPhysicalKeyPressed(Key.Down)?Direction.South:
   Input.IsPhysicalKeyPressed(Key.Left)?Direction.West:
   Input.IsPhysicalKeyPressed(Key.Right)?Direction.East:null;
  session.Tick(d);
 }
 public override void _Process(double delta){
  visual=visual.MoveToward(Center(session.World.Position),(float)delta*160);
  camera.Position=visual; QueueRedraw();
 }
 public override void _Draw(){
  for(int y=0;y<session.World.Height;y++) for(int x=0;x<session.World.Width;x++){
   var blocked=session.World.IsBlocked(new(x,y,0));
   DrawRect(new Rect2(x*32,y*32,31,31),blocked?new Color("#59645c"):new Color((x+y)%2==0?"#91ad72":"#9ab77a"));
  }
  DrawCircle(visual,11,new Color("#365d9e"));
 }
}
