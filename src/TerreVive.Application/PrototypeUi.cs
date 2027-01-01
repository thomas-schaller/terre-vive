using TerreVive.Domain;

namespace TerreVive.Application;

// The common labels describe a UI mock, not implemented health or inventory rules.
public static class PrototypeUi
{
    public const int HudWidth = 360;
    public const int HudHeight = 112;
    public const int PanelWidth = 440;
    public const int PanelHeight = 342;
    public static readonly string[] EquipmentSlots =
        ["TETE", "TORSE", "JAMBES", "PIEDS", "MAIN PRINCIPALE", "MAIN SECONDAIRE"];

    public static byte[] RenderHud()
    {
        var pixels = Background(HudWidth, HudHeight);
        Text(pixels, HudWidth, HudHeight, "JAUGES FICTIVES", 12, 8);
        Text(pixels, HudWidth, HudHeight, "SANTE", 12, 30);
        Text(pixels, HudWidth, HudHeight, "ENDURANCE", 12, 52);
        Fill(pixels, HudWidth, 144, 30, 200, 14, new(113, 178, 104));
        Fill(pixels, HudWidth, 144, 52, 200, 14, new(207, 183, 92));
        Fill(pixels, HudWidth, 12, 78, 150, 26, new(49, 73, 62));
        Fill(pixels, HudWidth, 172, 78, 176, 26, new(49, 73, 62));
        Text(pixels, HudWidth, HudHeight, "M CARTE", 20, 84);
        Text(pixels, HudWidth, HudHeight, "I INVENTAIRE", 180, 84);
        return pixels;
    }

    public static byte[] RenderPanel(PrototypeScreen screen, World world)
    {
        var pixels = Background(PanelWidth, PanelHeight);
        Fill(pixels, PanelWidth, 300, 10, 128, 28, new(49, 73, 62));
        Text(pixels, PanelWidth, PanelHeight, "FERMER", 314, 17);
        if (screen == PrototypeScreen.Map)
        {
            Text(pixels, PanelWidth, PanelHeight, "CARTE LOCALE", 12, 16);
            var map = PrototypeMap.Render(world);
            for (int y = 0; y < PrototypeMap.Size; y++)
                Array.Copy(map, y * PrototypeMap.Size * 4, pixels,
                    ((44 + y) * PanelWidth + 12) * 4, PrototypeMap.Size * 4);
            var colours = new[] { PrototypeTerrain.MapColor(TerrainType.Grass),
                PrototypeTerrain.MapColor(TerrainType.Forest), PrototypeTerrain.MapColor(TerrainType.Rock),
                PrototypeTerrain.MapColor(TerrainType.Water), new Rgb(100, 188, 255), new Rgb(222, 90, 75) };
            string[] labels = ["HERBE", "FORET", "ROCHE", "EAU", "JOUEUR", "PNJ"];
            for (int i = 0; i < labels.Length; i++)
            {
                Fill(pixels, PanelWidth, 268, 48 + i * 27, 12, 12, colours[i]);
                Text(pixels, PanelWidth, PanelHeight, labels[i], 288, 48 + i * 27);
            }
            Text(pixels, PanelWidth, PanelHeight, $"X {world.Position.X} Y {world.Position.Y}", 12, 300);
        }
        else
        {
            Text(pixels, PanelWidth, PanelHeight, "INVENTAIRE FICTIF", 12, 16);
            for (int i = 0; i < EquipmentSlots.Length; i++)
            {
                Fill(pixels, PanelWidth, 12, 48 + i * 38, 416, 30, new(40, 51, 46));
                Text(pixels, PanelWidth, PanelHeight, EquipmentSlots[i], 20, 56 + i * 38);
                Text(pixels, PanelWidth, PanelHeight, "VIDE", 360, 56 + i * 38);
            }
            Text(pixels, PanelWidth, PanelHeight, "MAQUETTE - AUCUN OBJET", 12, 300);
        }
        return pixels;
    }

    private static byte[] Background(int width, int height)
    {
        var pixels = new byte[width * height * 4];
        Fill(pixels, width, 0, 0, width, height, new(23, 31, 29));
        return pixels;
    }

    private static void Fill(byte[] pixels, int width, int x, int y, int w, int h, Rgb color)
    {
        for (int py = y; py < y + h; py++)
        for (int px = x; px < x + w; px++)
        {
            int offset = (py * width + px) * 4;
            pixels[offset] = color.Red; pixels[offset + 1] = color.Green; pixels[offset + 2] = color.Blue;
            pixels[offset + 3] = 255;
        }
    }

    private static void Text(byte[] pixels, int width, int height, string text, int x, int y) =>
        DiagnosticPanel.WriteText(pixels, width, height, text, x, y, 229, 239, 226);
}
