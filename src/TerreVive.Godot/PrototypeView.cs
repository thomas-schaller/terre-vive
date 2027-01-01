using Godot;
using System.Diagnostics;
using TerreVive.Application;
using TerreVive.Domain;

namespace TerreVive.Godot;

public partial class PrototypeView : Node2D
{
    private readonly PrototypeSession session = PrototypeSession.FromEnvironment();
    private Camera2D camera = null!;
    private Texture2D sprite = null!;
    private bool spaceWasDown;
    private bool f3WasDown;
    private readonly Stopwatch frameTimer = new();
    private ImageTexture diagnosticTexture = null!;
    private TextureRect diagnosticView = null!;
    private const int Cell = 32;

    public override void _Ready()
    {
        TextureFilter = TextureFilterEnum.Nearest;
        var image = Image.CreateFromData(PrototypeSprite.Size, PrototypeSprite.Size, false,
            Image.Format.Rgba8, PrototypeSprite.CreateRgba());
        sprite = ImageTexture.CreateFromImage(image);
        camera = new Camera2D { Position = Center(World.PlayerId) };
        AddChild(camera);
        camera.MakeCurrent();

        var layer = new CanvasLayer { Layer = 10 };
        AddChild(layer);
        using var initialImage = CreateDiagnosticImage(default);
        diagnosticTexture = ImageTexture.CreateFromImage(initialImage);
        diagnosticView = new TextureRect
        {
            Texture = diagnosticTexture,
            Position = new Vector2(DiagnosticPanel.Margin, DiagnosticPanel.Margin),
            MouseFilter = Control.MouseFilterEnum.Ignore,
            TextureFilter = TextureFilterEnum.Nearest
        };
        layer.AddChild(diagnosticView);
        frameTimer.Start();
    }

    private Vector2 Center(int id)
    {
        var p = session.VisualPosition(id);
        return new(p.X * Cell + Cell / 2f, p.Y * Cell + Cell / 2f);
    }

    public override void _Process(double delta)
    {
        if (Input.IsPhysicalKeyPressed(Key.Escape)) { GetTree().Quit(); return; }
        bool spaceDown = Input.IsPhysicalKeyPressed(Key.Space);
        if (spaceDown && !spaceWasDown) session.IsPaused = !session.IsPaused;
        spaceWasDown = spaceDown;
        bool f3Down = Input.IsPhysicalKeyPressed(Key.F3);
        if (f3Down && !f3WasDown) diagnosticView.Visible = !diagnosticView.Visible;
        f3WasDown = f3Down;

        Direction? direction = Input.IsPhysicalKeyPressed(Key.Up) ? Direction.North :
            Input.IsPhysicalKeyPressed(Key.Down) ? Direction.South :
            Input.IsPhysicalKeyPressed(Key.Left) ? Direction.West :
            Input.IsPhysicalKeyPressed(Key.Right) ? Direction.East : null;

        session.Advance(delta, direction);
        camera.Position = Center(World.PlayerId);
        session.Measurements.RecordFrame();
        var elapsed = frameTimer.Elapsed.TotalSeconds;
        if (elapsed >= 0.5)
        {
            var sample = session.Measurements.TakeSample(elapsed);
            frameTimer.Restart();
            using var image = CreateDiagnosticImage(sample);
            diagnosticTexture.Update(image);
        }
        QueueRedraw();
    }

    private Image CreateDiagnosticImage(DiagnosticSample sample) =>
        Image.CreateFromData(DiagnosticPanel.Width, DiagnosticPanel.Height, false,
            Image.Format.Rgba8, DiagnosticPanel.Render(session, sample, System.Environment.WorkingSet));

    public override void _Draw()
    {
        if (camera is null || sprite is null) return;
        var center = camera.Position;
        var half = GetViewportRect().Size / 2;
        var left = Math.Max(0, (int)Math.Floor((center.X - half.X) / Cell));
        var right = Math.Min(session.World.Width - 1, (int)Math.Floor((center.X + half.X) / Cell));
        var top = Math.Max(0, (int)Math.Floor((center.Y - half.Y) / Cell));
        var bottom = Math.Min(session.World.Height - 1, (int)Math.Floor((center.Y + half.Y) / Cell));

        for (int y = top; y <= bottom; y++)
        for (int x = left; x <= right; x++)
        {
            var color = session.World.IsBlocked(new(x, y, 0)) ? new Color("#59645c") :
                new Color((x + y) % 2 == 0 ? "#91ad72" : "#9ab77a");
            DrawRect(new Rect2(x * Cell, y * Cell, Cell - 1, Cell - 1), color);
        }

        foreach (var character in session.World.Characters)
        {
            var p = Center(character.Key);
            if (Math.Abs(p.X - center.X) > half.X + Cell || Math.Abs(p.Y - center.Y) > half.Y + Cell) continue;
            var color = character.Key == World.PlayerId ? new Color("#365d9e") : new Color("#b34b39");
            DrawTexture(sprite, (p - new Vector2(11, 11)).Floor(), color);
        }
    }
}
