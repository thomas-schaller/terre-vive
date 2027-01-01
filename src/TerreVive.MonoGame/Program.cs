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
    private const int Cell = 32;
    private readonly GraphicsDeviceManager graphics;
    private readonly PrototypeSession session = PrototypeSession.FromEnvironment();
    private readonly Stopwatch frameTimer = new();
    private SpriteBatch batch = null!;
    private Texture2D pixel = null!;
    private Texture2D sprite = null!;
    private bool spaceWasDown;
    private bool f3WasDown;
    private bool diagnosticsVisible = true;
    private Texture2D diagnosticTexture = null!;

    public PrototypeGame()
    {
        graphics = new(this) { PreferredBackBufferWidth = 960, PreferredBackBufferHeight = 640,
            SynchronizeWithVerticalRetrace = true };
        IsFixedTimeStep = false;
        Window.Title = "Terre Vive - MonoGame";
    }

    private Vector2 Center(int id)
    {
        var p = session.VisualPosition(id);
        return new(p.X * Cell + Cell / 2f, p.Y * Cell + Cell / 2f);
    }

    protected override void LoadContent()
    {
        batch = new(GraphicsDevice);
        pixel = new(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });
        sprite = new(GraphicsDevice, PrototypeSprite.Size, PrototypeSprite.Size);
        sprite.SetData(PrototypeSprite.CreateRgba());
        diagnosticTexture = new(GraphicsDevice, DiagnosticPanel.Width, DiagnosticPanel.Height);
        diagnosticTexture.SetData(DiagnosticPanel.Render(session, default, Environment.WorkingSet));
        frameTimer.Start();
    }

    protected override void Update(GameTime time)
    {
        var keys = Keyboard.GetState();
        if (keys.IsKeyDown(Keys.Escape)) { Exit(); return; }
        bool spaceDown = keys.IsKeyDown(Keys.Space);
        if (spaceDown && !spaceWasDown) session.IsPaused = !session.IsPaused;
        spaceWasDown = spaceDown;
        bool f3Down = keys.IsKeyDown(Keys.F3);
        if (f3Down && !f3WasDown) diagnosticsVisible = !diagnosticsVisible;
        f3WasDown = f3Down;

        Direction? direction = keys.IsKeyDown(Keys.Up) ? Direction.North :
            keys.IsKeyDown(Keys.Down) ? Direction.South :
            keys.IsKeyDown(Keys.Left) ? Direction.West :
            keys.IsKeyDown(Keys.Right) ? Direction.East : null;
        session.Advance(time.ElapsedGameTime.TotalSeconds, direction);
        base.Update(time);
    }

    protected override void Draw(GameTime time)
    {
        GraphicsDevice.Clear(Color.Black);
        var center = Center(World.PlayerId);
        var half = new Vector2(GraphicsDevice.Viewport.Width / 2f, GraphicsDevice.Viewport.Height / 2f);
        var offset = half - center;
        var left = Math.Max(0, (int)Math.Floor((center.X - half.X) / Cell));
        var right = Math.Min(session.World.Width - 1, (int)Math.Floor((center.X + half.X) / Cell));
        var top = Math.Max(0, (int)Math.Floor((center.Y - half.Y) / Cell));
        var bottom = Math.Min(session.World.Height - 1, (int)Math.Floor((center.Y + half.Y) / Cell));

        batch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: Matrix.CreateTranslation(offset.X, offset.Y, 0));
        for (int y = top; y <= bottom; y++)
        for (int x = left; x <= right; x++)
        {
            var color = session.World.IsBlocked(new(x, y, 0)) ? new Color(89, 100, 92) :
                (x + y) % 2 == 0 ? new Color(145, 173, 114) : new Color(154, 183, 122);
            batch.Draw(pixel, new Rectangle(x * Cell, y * Cell, Cell - 1, Cell - 1), color);
        }

        foreach (var character in session.World.Characters)
        {
            var p = Center(character.Key);
            if (Math.Abs(p.X - center.X) > half.X + Cell || Math.Abs(p.Y - center.Y) > half.Y + Cell) continue;
            var color = character.Key == World.PlayerId ? new Color(54, 93, 158) : new Color(179, 75, 57);
            batch.Draw(sprite, new Rectangle((int)Math.Floor(p.X - 11), (int)Math.Floor(p.Y - 11), 22, 22), color);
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

        if (diagnosticsVisible)
        {
            batch.Begin(samplerState: SamplerState.PointClamp);
            batch.Draw(diagnosticTexture, new Vector2(DiagnosticPanel.Margin, DiagnosticPanel.Margin), Color.White);
            batch.End();
        }
        base.Draw(time);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { diagnosticTexture?.Dispose(); sprite?.Dispose(); pixel?.Dispose(); batch?.Dispose(); }
        base.Dispose(disposing);
    }
}
