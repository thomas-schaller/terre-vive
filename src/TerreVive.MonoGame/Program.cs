using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TerreVive.Application;
using TerreVive.Domain;
namespace TerreVive.MonoGame;
public static class Program {
 [STAThread] public static void Main(){using var game=new PrototypeGame();game.Run();}
}
public sealed class PrototypeGame:Game {
 private readonly GraphicsDeviceManager graphics;
 private readonly PrototypeSession session=new();
 private SpriteBatch batch=null!;
 private Texture2D pixel=null!;
 private Vector2 visual;
 public PrototypeGame(){
  graphics=new(this){PreferredBackBufferWidth=960,PreferredBackBufferHeight=640};
  IsFixedTimeStep=true;TargetElapsedTime=TimeSpan.FromSeconds(1.0/60);
  Window.Title="Terre Vive - MonoGame";visual=Center(session.World.Position);
 }
 private static Vector2 Center(GridPosition p)=>new(p.X*32+16,p.Y*32+16);
 protected override void LoadContent(){batch=new(GraphicsDevice);pixel=new(GraphicsDevice,1,1);pixel.SetData(new[]{Color.White});}
 protected override void Update(GameTime time){
  var k=Keyboard.GetState();if(k.IsKeyDown(Keys.Escape)){Exit();return;}
  Direction? d=k.IsKeyDown(Keys.Up)?Direction.North:k.IsKeyDown(Keys.Down)?Direction.South:k.IsKeyDown(Keys.Left)?Direction.West:k.IsKeyDown(Keys.Right)?Direction.East:null;
  session.Tick(d);
  var diff=Center(session.World.Position)-visual;
  var step=(float)time.ElapsedGameTime.TotalSeconds*160;
  visual+=diff.Length()<=step?diff:Vector2.Normalize(diff)*step;
  base.Update(time);
 }
 protected override void Draw(GameTime time){
  GraphicsDevice.Clear(Color.Black);
  var offset=new Vector2(GraphicsDevice.Viewport.Width/2f,GraphicsDevice.Viewport.Height/2f)-visual;
  batch.Begin(samplerState:SamplerState.PointClamp,transformMatrix:Matrix.CreateTranslation(offset.X,offset.Y,0));
  for(int y=0;y<session.World.Height;y++) for(int x=0;x<session.World.Width;x++){
   var color=session.World.IsBlocked(new(x,y,0))?new Color(89,100,92):(x+y)%2==0?new Color(145,173,114):new Color(154,183,122);
   batch.Draw(pixel,new Rectangle(x*32,y*32,31,31),color);
  }
  batch.Draw(pixel,new Rectangle((int)visual.X-11,(int)visual.Y-11,22,22),new Color(54,93,158));
  batch.End();base.Draw(time);
 }
 protected override void Dispose(bool disposing){if(disposing){pixel?.Dispose();batch?.Dispose();}base.Dispose(disposing);}
}
