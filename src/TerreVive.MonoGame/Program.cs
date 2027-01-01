using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TerreVive.Application;
using TerreVive.Domain;

namespace TerreVive.MonoGame;

public static class Program
{
    [STAThread]
    public static void Main() { using var game = new PrototypeGame(); game.Run(); }
}

public sealed class PrototypeGame : Game
{
    private const int Cell = PrototypeTerrain.Size;
    private readonly GraphicsDeviceManager graphics;
    private readonly PrototypeSession session = PrototypeSession.FromEnvironment();
    private readonly BenchmarkSettings? benchmarkSettings = BenchmarkSettings.FromEnvironment();
    private BenchmarkRecorder? benchmark;
    private readonly Stopwatch frameTimer = new();
    private SpriteBatch batch = null!;
    private readonly Texture2D[,] sprites = new Texture2D[4, PrototypeSprite.FrameCount];
    private readonly Texture2D[] terrainTiles = new Texture2D[4];
    private Texture2D diagnosticTexture = null!, hudTexture = null!, panelTexture = null!;
    private KeyboardState previousKeys;
    private MouseState previousMouse;
    private bool diagnosticsVisible = true;
    private PrototypeScreen displayedScreen;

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
        foreach (var terrain in Enum.GetValues<TerrainType>())
            terrainTiles[(int)terrain] = Texture(Cell, Cell, PrototypeTerrain.CreateRgba(terrain));

        diagnosticTexture = Texture(DiagnosticPanel.Width, DiagnosticPanel.Height,
            DiagnosticPanel.Render(session, default, Environment.WorkingSet));
        hudTexture = Texture(PrototypeUi.HudWidth, PrototypeUi.HudHeight, PrototypeUi.RenderHud());
        panelTexture = new(GraphicsDevice, PrototypeUi.PanelWidth, PrototypeUi.PanelHeight);
        frameTimer.Start();
        if (benchmarkSettings is not null)
            benchmark = new BenchmarkRecorder(benchmarkSettings, "monogame",
                typeof(Game).Assembly.GetName().Version?.ToString() ?? "unknown", session);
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

        if (Pressed(Keys.Escape))
        {
            if (screenWasOpen) session.CloseScreen();
            else { Exit(); return; }
        }
        if (Pressed(Keys.Space) && session.Screen == PrototypeScreen.None) session.IsPaused = !session.IsPaused;
        if (Pressed(Keys.F3)) diagnosticsVisible = !diagnosticsVisible;
        if (Pressed(Keys.M)) session.ToggleScreen(PrototypeScreen.Map);
        if (Pressed(Keys.I)) session.ToggleScreen(PrototypeScreen.Inventory);
        previousKeys = keys;

        var mouse = Mouse.GetState();
        if (mouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton != ButtonState.Pressed)
        {
            var panel = PanelPosition;
            var hud = HudPosition;
            if (session.Screen != PrototypeScreen.None &&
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
        if (!screenWasOpen) session.Advance(time.ElapsedGameTime.TotalSeconds, direction);
        base.Update(time);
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
            if (session.World.TryGetTerrain(new(x, y, 0), out var terrain))
                batch.Draw(terrainTiles[(int)terrain], new Rectangle(x * Cell, y * Cell, Cell, Cell), light);

        foreach (var character in session.World.Characters)
        {
            var p = Center(character.Key);
            if (Math.Abs(p.X - center.X) > half.X + Cell || Math.Abs(p.Y - center.Y) > half.Y + Cell) continue;
            var tint = character.Key == World.PlayerId ? new Rgb(82, 127, 206) : new Rgb(220, 105, 81);
            var lit = tint.Multiply(ambient);
            var pose = session.VisualAnimation(character.Key);
            batch.Draw(sprites[(int)pose.Direction, pose.Frame],
                new Rectangle((int)Math.Floor(p.X - 11), (int)Math.Floor(p.Y - 11), PrototypeSprite.Size, PrototypeSprite.Size),
                new Color(lit.Red, lit.Green, lit.Blue));
        }
        batch.End();

        session.Measurements.RecordFrame();
        var elapsed = frameTimer.Elapsed.TotalSeconds;
        if (elapsed >= 0.5)
        {
            var sample = session.Measurements.TakeSample(elapsed);
            frameTimer.Restart();
            diagnosticTexture.SetData(DiagnosticPanel.Render(session, sample, Environment.WorkingSet));
        }
        if (session.Screen != displayedScreen && session.Screen != PrototypeScreen.None)
            panelTexture.SetData(PrototypeUi.RenderPanel(session.Screen, session.World));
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
            foreach (var sprite in sprites) sprite?.Dispose();
            foreach (var tile in terrainTiles) tile?.Dispose();
            batch?.Dispose();
        }
        base.Dispose(disposing);
    }
}
