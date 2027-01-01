using Godot;
using System.Diagnostics;
using TerreVive.Application;
using TerreVive.Domain;

namespace TerreVive.Godot;

public partial class PrototypeView : Node2D
{
    private readonly PrototypeSession session = PrototypeSession.FromEnvironment();
    private BenchmarkRecorder? benchmark;
    private Camera2D camera = null!;
    private CanvasModulate daylight = null!;
    private readonly Texture2D[,] sprites = new Texture2D[4, PrototypeSprite.FrameCount];
    private readonly Texture2D[] terrainTiles = new Texture2D[4];
    private bool spaceWasDown, f3WasDown, escapeWasDown;
    private readonly Stopwatch frameTimer = new();
    private ImageTexture diagnosticTexture = null!;
    private TextureRect diagnosticView = null!;
    private Panel hud = null!, mapPanel = null!, inventoryPanel = null!;
    private TextureRect mapView = null!;
    private Label mapPosition = null!;
    private PrototypeScreen displayedScreen;
    private const int Cell = PrototypeTerrain.Size;

    public override void _Ready()
    {
        TextureFilter = TextureFilterEnum.Nearest;
        foreach (var direction in Enum.GetValues<Direction>())
        for (int frame = 0; frame < PrototypeSprite.FrameCount; frame++)
            sprites[(int)direction, frame] = Texture(PrototypeSprite.Size, PrototypeSprite.Size,
                PrototypeSprite.CreateRgba(direction, frame));
        foreach (var terrain in Enum.GetValues<TerrainType>())
            terrainTiles[(int)terrain] = Texture(Cell, Cell, PrototypeTerrain.CreateRgba(terrain));

        camera = new Camera2D { Position = Center(World.PlayerId) };
        AddChild(camera);
        camera.MakeCurrent();
        daylight = new CanvasModulate();
        AddChild(daylight);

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

        // Native Godot controls are deliberately used for this UI comparison.
        var uiLayer = new CanvasLayer { Layer = 11 };
        AddChild(uiLayer);
        BuildUi(uiLayer);
        UpdateUi();
        frameTimer.Start();
        var settings = BenchmarkSettings.FromEnvironment();
        if (settings is not null)
        {
            DisplayServer.WindowSetVsyncMode(settings.Vsync
                ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
            benchmark = new BenchmarkRecorder(settings, "godot",
                Engine.GetVersionInfo()["string"].AsString(), session);
        }
    }

    public override void _ExitTree() => benchmark?.Dispose();

    private static ImageTexture Texture(int width, int height, byte[] bytes)
    {
        using var image = Image.CreateFromData(width, height, false, Image.Format.Rgba8, bytes);
        return ImageTexture.CreateFromImage(image);
    }

    private Vector2 Center(int id)
    {
        var p = session.VisualPosition(id);
        return new(p.X * Cell + Cell / 2f, p.Y * Cell + Cell / 2f);
    }

    private static bool Press(Key key, ref bool wasDown)
    {
        bool down = Input.IsPhysicalKeyPressed(key);
        bool pressed = down && !wasDown;
        wasDown = down;
        return pressed;
    }

    // Handle logical keys before GUI controls can consume the event.
    // Unicode also covers layouts where the physical key differs from QWERTY.
    public override void _Input(InputEvent inputEvent)
    {
        if (benchmark is not null || inputEvent is not InputEventKey key || !key.Pressed || key.Echo ||
            key.CtrlPressed || key.AltPressed || key.MetaPressed) return;

        if (key.Keycode == Key.M || key.Unicode == 'm' || key.Unicode == 'M')
            session.ToggleScreen(PrototypeScreen.Map);
        else if (key.Keycode == Key.I || key.Unicode == 'i' || key.Unicode == 'I')
            session.ToggleScreen(PrototypeScreen.Inventory);
        else return;

        // Prevent the GUI from handling the same shortcut again.
        GetViewport().SetInputAsHandled();
    }

    public override void _Process(double delta)
    {
        if (benchmark is not null)
        {
            session.Advance(delta, null);
        }
        else
        {
            bool screenWasOpen = displayedScreen != PrototypeScreen.None || session.Screen != PrototypeScreen.None;
            if (Press(Key.Escape, ref escapeWasDown))
            {
                if (session.Screen != PrototypeScreen.None) session.CloseScreen();
                else { GetTree().Quit(); return; }
            }
            if (Press(Key.Space, ref spaceWasDown) && session.Screen == PrototypeScreen.None)
                session.IsPaused = !session.IsPaused;
            if (Press(Key.F3, ref f3WasDown)) diagnosticView.Visible = !diagnosticView.Visible;

            Direction? direction = Input.IsPhysicalKeyPressed(Key.Up) ? Direction.North :
                Input.IsPhysicalKeyPressed(Key.Down) ? Direction.South :
                Input.IsPhysicalKeyPressed(Key.Left) ? Direction.West :
                Input.IsPhysicalKeyPressed(Key.Right) ? Direction.East : null;

            // A closing frame is not counted as active time.
            if (!screenWasOpen) session.Advance(delta, direction);
        }
        camera.Position = Center(World.PlayerId);
        var ambient = Daylight.Ambient(session.VirtualSecondsOfDay);
        daylight.Color = new Color(ambient.Red / 255f, ambient.Green / 255f, ambient.Blue / 255f);
        UpdateUi();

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
        if (benchmark is not null)
        {
            var viewport = GetViewportRect().Size;
            if (benchmark.ObserveFrame((int)viewport.X, (int)viewport.Y)) GetTree().Quit();
        }
    }

    private Image CreateDiagnosticImage(DiagnosticSample sample) =>
        Image.CreateFromData(DiagnosticPanel.Width, DiagnosticPanel.Height, false,
            Image.Format.Rgba8, DiagnosticPanel.Render(session, sample, System.Environment.WorkingSet));

    private void BuildUi(CanvasLayer layer)
    {
        hud = new Panel { Size = new(PrototypeUi.HudWidth, PrototypeUi.HudHeight) };
        layer.AddChild(hud);
        AddLabel(hud, "Jauges fictives", 12, 4);
        hud.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = new Color("#171f1d") });
        AddGauge(hud, "Santé", 28, new Color("#71b268"));
        AddGauge(hud, "Endurance", 50, new Color("#cfb75c"));
        AddButton(hud, "M • Carte", 12, 78, 150, () => { if (benchmark is null) session.ToggleScreen(PrototypeScreen.Map); });
        AddButton(hud, "I • Inventaire", 172, 78, 176, () => { if (benchmark is null) session.ToggleScreen(PrototypeScreen.Inventory); });

        mapPanel = CreatePanel(layer, "Carte locale");
        mapView = new TextureRect
        {
            Position = new(12, 44),
            Size = new(PrototypeMap.Size, PrototypeMap.Size),
            TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        mapPanel.AddChild(mapView);
        string[] labels = ["Herbe", "Forêt", "Roche", "Eau", "Joueur", "PNJ"];
        var colours = new[] { PrototypeTerrain.MapColor(TerrainType.Grass), PrototypeTerrain.MapColor(TerrainType.Forest),
            PrototypeTerrain.MapColor(TerrainType.Rock), PrototypeTerrain.MapColor(TerrainType.Water),
            new Rgb(100, 188, 255), new Rgb(222, 90, 75) };
        for (int i = 0; i < labels.Length; i++)
        {
            var rgb = colours[i];
            mapPanel.AddChild(new ColorRect { Position = new(268, 48 + i * 27), Size = new(12, 12),
                Color = new Color(rgb.Red / 255f, rgb.Green / 255f, rgb.Blue / 255f) });
            AddLabel(mapPanel, labels[i], 288, 44 + i * 27);
        }
        mapPosition = AddLabel(mapPanel, "", 12, 297);

        inventoryPanel = CreatePanel(layer, "Inventaire fictif");
        for (int i = 0; i < PrototypeUi.EquipmentSlots.Length; i++)
        {
            var row = new Panel { Position = new(12, 48 + i * 38), Size = new(416, 30) };
            inventoryPanel.AddChild(row);
            AddLabel(row, PrototypeUi.EquipmentSlots[i], 8, 3);
            AddLabel(row, "Vide", 348, 3);
        }
        AddLabel(inventoryPanel, "Maquette — aucun objet", 12, 297);
    }

    private Panel CreatePanel(CanvasLayer layer, string title)
    {
        var panel = new Panel { Size = new(PrototypeUi.PanelWidth, PrototypeUi.PanelHeight), Visible = false };
        layer.AddChild(panel);
        AddLabel(panel, title, 12, 10);
        AddButton(panel, "Fermer", 300, 10, 128, session.CloseScreen);
        return panel;
    }

    private static Label AddLabel(Control parent, string text, int x, int y)
    {
        var label = new Label { Text = text, Position = new(x, y), MouseFilter = Control.MouseFilterEnum.Ignore };
        parent.AddChild(label);
        return label;
    }

    private static void AddGauge(Control parent, string title, int y, Color fillColor)
    {
        AddLabel(parent, title, 12, y - 4);
        var gauge = new ProgressBar
        {
            Position = new(144, y + 2),
            CustomMinimumSize = new(200, 14),
            ShowPercentage = false,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            MinValue = 0,
            MaxValue = 100
        };
        // Do not rely on the current Godot default theme's progress textures.
        gauge.AddThemeStyleboxOverride("background", new StyleBoxFlat { BgColor = new Color("#35443d") });
        gauge.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = fillColor });
        parent.AddChild(gauge);
        gauge.Size = new(200, 14);
        gauge.Value = 100;
    }

    private static void AddButton(Control parent, string title, int x, int y, int width, Action action)
    {
        var button = new Button { Text = title, Position = new(x, y), Size = new(width, 26),
            FocusMode = Control.FocusModeEnum.None };
        button.Pressed += action;
        parent.AddChild(button);
    }

    private void UpdateUi()
    {
        var viewport = GetViewportRect().Size;
        hud.Position = new(12, Math.Max(0, viewport.Y - PrototypeUi.HudHeight - 12));
        var panelPosition = new Vector2(Math.Max(0, (viewport.X - PrototypeUi.PanelWidth) / 2),
            Math.Max(0, (viewport.Y - PrototypeUi.PanelHeight) / 2));
        mapPanel.Position = inventoryPanel.Position = panelPosition;
        mapPanel.Visible = session.Screen == PrototypeScreen.Map;
        inventoryPanel.Visible = session.Screen == PrototypeScreen.Inventory;
        if (session.Screen != displayedScreen && mapPanel.Visible)
        {
            mapView.Texture = Texture(PrototypeMap.Size, PrototypeMap.Size, PrototypeMap.Render(session.World));
            mapPosition.Text = $"X {session.World.Position.X}  Y {session.World.Position.Y}";
        }
        displayedScreen = session.Screen;
    }

    public override void _Draw()
    {
        if (camera is null) return;
        var center = camera.Position;
        var half = GetViewportRect().Size / 2;
        var left = (int)Math.Floor((center.X - half.X) / Cell);
        var right = (int)Math.Floor((center.X + half.X) / Cell);
        var top = (int)Math.Floor((center.Y - half.Y) / Cell);
        var bottom = (int)Math.Floor((center.Y + half.Y) / Cell);

        for (int y = top; y <= bottom; y++)
        for (int x = left; x <= right; x++)
            if (session.World.TryGetTerrain(new(x, y, 0), out var terrain))
                DrawTexture(terrainTiles[(int)terrain], new Vector2(x * Cell, y * Cell));

        foreach (var character in session.World.Characters)
        {
            var p = Center(character.Key);
            if (Math.Abs(p.X - center.X) > half.X + Cell || Math.Abs(p.Y - center.Y) > half.Y + Cell) continue;
            var color = character.Key == World.PlayerId ? new Color("#527fce") : new Color("#dc6951");
            var pose = session.VisualAnimation(character.Key);
            DrawTexture(sprites[(int)pose.Direction, pose.Frame], (p - new Vector2(11, 11)).Floor(), color);
        }
    }
}
