using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TerreVive.Application;
using TerreVive.Domain;
using TerreVive.Infrastructure;

namespace TerreVive.MonoGame;

public static class Program
{
    [STAThread]
    public static void Main() { using var game = new PrototypeGame(); game.Run(); game.SaveOnExit(); }
}

public sealed class PrototypeGame : Game
{
    private const int Cell = PrototypeTerrain.DisplaySize;
    private const int SpriteScale = 2;
    private readonly GraphicsDeviceManager graphics;
    private PrototypeSession session = PrototypeSession.FromEnvironment();
    private readonly BenchmarkSettings? benchmarkSettings = BenchmarkSettings.FromEnvironment();
    private BenchmarkRecorder? benchmark;
    private readonly Stopwatch frameTimer = new();
    private SpriteBatch batch = null!;
    private readonly Texture2D[,] sprites = new Texture2D[4, PrototypeSprite.FrameCount];
    private Texture2D sleepingSprite = null!;
    private readonly Texture2D[] sleepIndicators = new Texture2D[SleepIndicator.FrameCount];
    private readonly Texture2D[] terrainTiles = new Texture2D[4];
    private Texture2D diagnosticTexture = null!, hudTexture = null!, panelTexture = null!;
    private KeyboardState previousKeys;
    private MouseState previousMouse;
    private bool diagnosticsVisible = true;
    private PrototypeScreen displayedScreen;
    private int selectedItem;
    private bool inventoryDirty;
    private Texture2D marker = null!;
    private readonly ISaveStore saves = new JsonSaveStore(JsonSaveStore.DefaultDirectory);
    private string saveSlot = "quick";
    private long lastAutoTick;
    private bool skipElapsed;

    public PrototypeGame()
    {
        graphics = new(this) { PreferredBackBufferWidth = 960, PreferredBackBufferHeight = 640,
            SynchronizeWithVerticalRetrace = benchmarkSettings?.Vsync ?? true };
        IsFixedTimeStep = false;
        IsMouseVisible = true;
        Window.Title = "Terre Vive - MonoGame";
    }

    private Vector2 Center(int id)
    {
        var p = session.VisualPosition(id);
        return new(p.X * Cell + Cell / 2f, p.Y * Cell + Cell / 2f);
    }

    private Texture2D Texture(int width, int height, byte[] pixels)
    {
        var texture = new Texture2D(GraphicsDevice, width, height);
        texture.SetData(pixels);
        return texture;
    }

    protected override void LoadContent()
    {
        batch = new(GraphicsDevice);
        foreach (var direction in Enum.GetValues<Direction>())
        for (int frame = 0; frame < PrototypeSprite.FrameCount; frame++)
            sprites[(int)direction, frame] = Texture(PrototypeSprite.Size, PrototypeSprite.Size,
                PrototypeSprite.CreateRgba(direction, frame));
        sleepingSprite = Texture(PrototypeSprite.Size, PrototypeSprite.Size, PrototypeSprite.CreateSleepingRgba());
        for (int frame=0;frame<SleepIndicator.FrameCount;frame++)
            sleepIndicators[frame]=Texture(SleepIndicator.Width,SleepIndicator.Height,SleepIndicator.CreateRgba(frame));
        foreach (var terrain in Enum.GetValues<TerrainType>())
            terrainTiles[(int)terrain] = Texture(PrototypeTerrain.Size, PrototypeTerrain.Size, PrototypeTerrain.CreateRgba(terrain));

        diagnosticTexture = Texture(DiagnosticPanel.Width, DiagnosticPanel.Height,
            DiagnosticPanel.Render(session, default, Environment.WorkingSet));
        hudTexture = Texture(PrototypeUi.HudWidth, PrototypeUi.HudHeight, PrototypeUi.RenderHud(session));
        panelTexture = new(GraphicsDevice, PrototypeUi.PanelWidth, PrototypeUi.PanelHeight);
        marker = new(GraphicsDevice,1,1);
        marker.SetData(new[] { Color.White });
        frameTimer.Start();
        if (benchmarkSettings is not null)
            benchmark = new BenchmarkRecorder(benchmarkSettings, "monogame",
                typeof(Game).Assembly.GetName().Version?.ToString() ?? "unknown", session);
        else if (!saves.Exists("auto")) Save("auto",quiet:true);
    }

    private Point HudPosition => new(12, Math.Max(0, GraphicsDevice.Viewport.Height - PrototypeUi.HudHeight - 12));
    private Point PanelPosition => new(Math.Max(0, (GraphicsDevice.Viewport.Width - PrototypeUi.PanelWidth) / 2),
        Math.Max(0, (GraphicsDevice.Viewport.Height - PrototypeUi.PanelHeight) / 2));

    protected override void Update(GameTime time)
    {
        if (benchmark is not null)
        {
            session.Advance(time.ElapsedGameTime.TotalSeconds, null);
            base.Update(time);
            return;
        }
        var keys = Keyboard.GetState();
        bool Pressed(Keys key) => keys.IsKeyDown(key) && !previousKeys.IsKeyDown(key);
        bool screenWasOpen = session.Screen != PrototypeScreen.None;
        bool skip = skipElapsed; skipElapsed=false;
        if (keys.IsKeyDown(Keys.LeftControl) || keys.IsKeyDown(Keys.RightControl))
        {
            for (int i=0;i<=3;i++)
                if (Pressed((Keys)((int)Keys.D0+i)))
                {
                    saveSlot=i==0?"quick":i.ToString();
                    session.Report("SLOT "+saveSlot.ToUpperInvariant());
                    previousKeys=keys; return;
                }
        }
        if (Pressed(Keys.F5)) { Save(saveSlot); previousKeys=keys; return; }
        if (Pressed(Keys.F9) || Pressed(Keys.F8))
        {
            Load(Pressed(Keys.F8)?"auto":saveSlot); previousKeys=keys; return;
        }

        if (Pressed(Keys.Escape))
        {
            if (screenWasOpen) session.CloseScreen();
            else { Exit(); return; }
        }
        if (Pressed(Keys.Space) && session.Screen == PrototypeScreen.None) session.IsPaused = !session.IsPaused;
        if (Pressed(Keys.F3)) diagnosticsVisible = !diagnosticsVisible;
        if (Pressed(Keys.M)) session.ToggleScreen(PrototypeScreen.Map);
        if (Pressed(Keys.I)) session.ToggleScreen(PrototypeScreen.Inventory);
        if (Pressed(Keys.C)) session.ToggleScreen(PrototypeScreen.Communities);
        var mouse = Mouse.GetState();
        var aim = Aim(mouse);
        if (session.Screen == PrototypeScreen.Inventory)
        {
            for (int i = 0; i < Enum.GetValues<ItemKind>().Length; i++)
                if (Pressed((Keys)((int)Keys.D1+i))) { selectedItem = i; inventoryDirty = true; }
            if (Pressed(Keys.Enter)) { session.TryEquip((ItemKind)selectedItem); inventoryDirty = true; }
            if (Pressed(Keys.U)) { session.TryEquip(null); inventoryDirty = true; }
            if (Pressed(Keys.D)) { session.TryDrop((ItemKind)selectedItem); inventoryDirty = true; }
        }
        else if (!session.IsPaused)
        {
            if (Pressed(Keys.E)) session.TryExtract(aim);
            if (Pressed(Keys.F)) session.TryAttack(aim);
            if (Pressed(Keys.G)) session.TryPickup();
            if (Pressed(Keys.H)) session.TryBandage();
        }
        session.SetGuard(aim,keys.IsKeyDown(Keys.B));
        session.IsRunning = keys.IsKeyDown(Keys.LeftShift) || keys.IsKeyDown(Keys.RightShift);
        previousKeys = keys;
        if (mouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton != ButtonState.Pressed)
        {
            var panel = PanelPosition;
            var hud = HudPosition;
            if (session.Screen == PrototypeScreen.Inventory &&
                new Rectangle(panel.X+12,panel.Y+70,416,7*27).Contains(mouse.Position))
            {
                selectedItem = (mouse.Y-panel.Y-70)/27;
                inventoryDirty = true;
            }
            else if (session.Screen != PrototypeScreen.None &&
                new Rectangle(panel.X + 300, panel.Y + 10, 128, 28).Contains(mouse.Position))
                session.CloseScreen();
            else if (session.Screen == PrototypeScreen.None ||
                !new Rectangle(panel.X, panel.Y, PrototypeUi.PanelWidth, PrototypeUi.PanelHeight).Contains(mouse.Position))
            {
                if (new Rectangle(hud.X + 12, hud.Y + 78, 150, 26).Contains(mouse.Position))
                    session.ToggleScreen(PrototypeScreen.Map);
                else if (new Rectangle(hud.X + 172, hud.Y + 78, 176, 26).Contains(mouse.Position))
                    session.ToggleScreen(PrototypeScreen.Inventory);
            }
        }
        previousMouse = mouse;

        Direction? direction = keys.IsKeyDown(Keys.Up) ? Direction.North :
            keys.IsKeyDown(Keys.Down) ? Direction.South :
            keys.IsKeyDown(Keys.Left) ? Direction.West :
            keys.IsKeyDown(Keys.Right) ? Direction.East : null;
        if (!screenWasOpen && !skip) session.Advance(time.ElapsedGameTime.TotalSeconds, direction);
        if (!session.PlayerDead && session.TickCount-lastAutoTick>=3600)
        {
            lastAutoTick=session.TickCount;
            Save("auto",quiet:true);
        }
        base.Update(time);
    }

    private void Save(string slot,bool quiet=false)
    {
        if (benchmarkSettings is not null || session.PlayerDead) return;
        try
        {
            saves.Save(slot,session.Capture());
            if (!quiet) session.Report("SAUVE "+slot.ToUpperInvariant());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
        {
            Console.Error.WriteLine(error.Message);
            session.Report("ECHEC SAUVEGARDE");
        }
        skipElapsed=true;
    }

    private void Load(string slot)
    {
        try
        {
            // Validate and restore entirely before replacing the running session.
            var restored=PrototypeSession.Restore(saves.Load(slot));
            session=restored;
            lastAutoTick=session.TickCount;
            inventoryDirty=true;
            frameTimer.Restart();
            session.Report("CHARGE "+slot.ToUpperInvariant());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or
            InvalidOperationException or ArgumentException or NullReferenceException or KeyNotFoundException)
        {
            Console.Error.WriteLine(error.Message);
            session.Report("ECHEC CHARGEMENT");
        }
        skipElapsed=true;
    }

    public void SaveOnExit() => Save("auto",quiet:true);

    private GridPosition Aim(MouseState mouse)
    {
        double dx = mouse.X - GraphicsDevice.Viewport.Width / 2.0;
        double dy = mouse.Y - GraphicsDevice.Viewport.Height / 2.0;
        var position = session.World.Position;
        if (Math.Abs(dx) < 1 && Math.Abs(dy) < 1) return position.Step(Direction.South);
        int x = Math.Abs(dx) >= Math.Abs(dy) * 0.414 ? Math.Sign(dx) : 0;
        int y = Math.Abs(dy) >= Math.Abs(dx) * 0.414 ? Math.Sign(dy) : 0;
        return position with { X = position.X+x, Y = position.Y+y };
    }

    protected override void Draw(GameTime time)
    {
        GraphicsDevice.Clear(Color.Black);
        var center = Center(World.PlayerId);
        var half = new Vector2(GraphicsDevice.Viewport.Width / 2f, GraphicsDevice.Viewport.Height / 2f);
        var offset = half - center;
        var left = (int)Math.Floor((center.X - half.X) / Cell);
        var right = (int)Math.Floor((center.X + half.X) / Cell);
        var top = (int)Math.Floor((center.Y - half.Y) / Cell);
        var bottom = (int)Math.Floor((center.Y + half.Y) / Cell);

        // MonoGame applies ambient lighting explicitly to each world draw.
        var ambient = Daylight.Ambient(session.VirtualSecondsOfDay);
        var light = new Color(ambient.Red, ambient.Green, ambient.Blue);
        batch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: Matrix.CreateTranslation(offset.X, offset.Y, 0));
        for (int y = top; y <= bottom; y++)
        for (int x = left; x <= right; x++)
        {
            var position = new GridPosition(x,y,0);
            if (session.World.TryGetTerrain(position, out var terrain))
                batch.Draw(terrainTiles[(int)terrain], new Rectangle(x * Cell, y * Cell, Cell, Cell), light);
            if (session.World.IsBuilding(position))
            {
                var home=session.Communities.AtBuilding(position);
                var roof=home is { IsActive:true } ? home.Kind==CommunityKind.Camp ? new Rgb(146,77,52) : new Rgb(170,120,67) : new Rgb(98,98,93);
                var litRoof=roof.Multiply(ambient);
                batch.Draw(marker,new Rectangle(x*Cell+5,y*Cell+5,Cell-10,Cell-10),new Color(litRoof.Red,litRoof.Green,litRoof.Blue));
                batch.Draw(marker,new Rectangle(x*Cell+Cell/2-7,y*Cell+Cell/2,14,Cell/2-5),new Color(64,43,30));
            }
            if (session.World.HasGroundItems(position))
                batch.Draw(marker,new Rectangle(x*Cell+22,y*Cell+22,20,20),Color.Gold);
        }
        if (benchmark is null && !session.IsPaused)
        {
            var target = session.Gameplay.ActionTarget(0) ?? Aim(Mouse.GetState());
            if (session.World.IsAdjacent(0,target,true))
            {
                var outline = new Rectangle(target.X*Cell,target.Y*Cell,Cell,Cell);
                batch.Draw(marker,new Rectangle(outline.X,outline.Y,Cell,2),Color.Yellow);
                batch.Draw(marker,new Rectangle(outline.X,outline.Bottom-2,Cell,2),Color.Yellow);
                batch.Draw(marker,new Rectangle(outline.X,outline.Y,2,Cell),Color.Yellow);
                batch.Draw(marker,new Rectangle(outline.Right-2,outline.Y,2,Cell),Color.Yellow);
            }
        }

        foreach (var character in session.World.Characters)
        {
            var p = Center(character.Key);
            if (Math.Abs(p.X - center.X) > half.X + Cell || Math.Abs(p.Y - center.Y) > half.Y + Cell) continue;
            var actor = session.Gameplay.Actor(character.Key);
            var visual=CharacterVisual.For(character.Key==World.PlayerId,session.Communities.ForActor(character.Key)?.FactionId,
                actor.Sleeping,actor.ThreatId is not null);
            var lit=visual.Tint.Multiply(ambient);
            var sprite=sleepingSprite;
            if(!visual.Sleeping)
            {
                var pose=session.VisualAnimation(character.Key);
                sprite=sprites[(int)pose.Direction,pose.Frame];
            }
            batch.Draw(sprite,
                new Rectangle((int)Math.Floor(p.X - PrototypeSprite.Size * SpriteScale / 2f), (int)Math.Floor(p.Y - PrototypeSprite.Size * SpriteScale / 2f), PrototypeSprite.Size * SpriteScale, PrototypeSprite.Size * SpriteScale),
                new Color(lit.Red,lit.Green,lit.Blue));
            if(actor.Inventory.MainHand is not null)
                batch.Draw(marker,visual.Sleeping ? new Rectangle((int)p.X+2,(int)p.Y+13,20,6) :
                    new Rectangle((int)p.X+16,(int)p.Y-4,8,20),Color.Silver);
            if(actor.Inventory.ShieldEquipped)
                batch.Draw(marker,visual.Sleeping ? new Rectangle((int)p.X-23,(int)p.Y+12,18,10) :
                    new Rectangle((int)p.X-24,(int)p.Y-4,10,18),Color.SteelBlue);
            if(actor.Health<100)
                batch.Draw(marker,new Rectangle((int)p.X-24,(int)p.Y+(visual.Sleeping?24:-32),actor.Health*48/100,6),Color.LimeGreen);
            if(!visual.Sleeping && (session.Gameplay.CurrentActivity(character.Key)==ActorActivity.Attack || session.Gameplay.IsGuarding(character.Key)))
                batch.Draw(marker,new Rectangle((int)p.X-24,(int)p.Y+24,48,6),session.Gameplay.IsGuarding(character.Key)?Color.LightBlue:Color.OrangeRed);
            if(visual.ThreatMarker)
            {
                batch.Draw(marker,new Rectangle((int)p.X+23,(int)p.Y-23,4,10),Color.OrangeRed);
                batch.Draw(marker,new Rectangle((int)p.X+23,(int)p.Y-10,4,4),Color.OrangeRed);
            }
            if(visual.Sleeping)
            {
                int frame=SleepIndicator.FrameAt(session.TickCount,character.Key);
                // The indicator is a UI cue, not part of the lit world sprite.
                batch.Draw(sleepIndicators[frame],new Rectangle((int)p.X+4,(int)p.Y-31,
                    SleepIndicator.Width,SleepIndicator.Height),Color.White);
            }
        }
        batch.End();

        session.Measurements.RecordFrame();
        var elapsed = frameTimer.Elapsed.TotalSeconds;
        if (elapsed >= 0.5)
        {
            var sample = session.Measurements.TakeSample(elapsed);
            frameTimer.Restart();
            diagnosticTexture.SetData(DiagnosticPanel.Render(session, sample, Environment.WorkingSet));
            var mouse = Mouse.GetState();
            var hovered = new GridPosition((int)Math.Floor((mouse.X-offset.X)/Cell), (int)Math.Floor((mouse.Y-offset.Y)/Cell),0);
            hudTexture.SetData(PrototypeUi.RenderHud(session,benchmark is null ? session.World.CharacterAt(hovered) : null));
        }
        if ((session.Screen != displayedScreen || inventoryDirty) && session.Screen != PrototypeScreen.None)
            panelTexture.SetData(PrototypeUi.RenderPanel(session.Screen, session,selectedItem));
        inventoryDirty = false;
        displayedScreen = session.Screen;

        // Explicit screen-space drawing and hit testing, without a UI library.
        batch.Begin(samplerState: SamplerState.PointClamp);
        if (diagnosticsVisible)
            batch.Draw(diagnosticTexture, new Vector2(DiagnosticPanel.Margin, DiagnosticPanel.Margin), Color.White);
        batch.Draw(hudTexture, HudPosition.ToVector2(), Color.White);
        if (session.Screen != PrototypeScreen.None)
            batch.Draw(panelTexture, PanelPosition.ToVector2(), Color.White);
        batch.End();
        base.Draw(time);
        if (benchmark?.ObserveFrame(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height) == true)
            Exit();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            benchmark?.Dispose();
            diagnosticTexture?.Dispose();
            hudTexture?.Dispose();
            panelTexture?.Dispose();
            marker?.Dispose();
            sleepingSprite?.Dispose();
            foreach(var indicator in sleepIndicators) indicator?.Dispose();
            foreach (var sprite in sprites) sprite?.Dispose();
            foreach (var tile in terrainTiles) tile?.Dispose();
            batch?.Dispose();
        }
        base.Dispose(disposing);
    }
}
