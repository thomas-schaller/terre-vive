using TerreVive.Domain;

namespace TerreVive.Application;

public enum PrototypeScreen { None, Map, Inventory, Communities }

public readonly record struct Rgb(byte Red, byte Green, byte Blue)
{
    public Rgb Multiply(Rgb light) => new((byte)(Red * light.Red / 255),
        (byte)(Green * light.Green / 255), (byte)(Blue * light.Blue / 255));
}

public static class Daylight
{
    public static bool IsDay(int secondsOfDay) => secondsOfDay >= 7 * 3600 && secondsOfDay < 19 * 3600;

    // Visual-only transition: one virtual hour either side of sunrise/sunset.
    public static Rgb Ambient(int secondsOfDay)
    {
        double hours = (secondsOfDay % 86400) / 3600.0;
        double amount = Math.Clamp(Math.Min((hours - 6) / 2, (20 - hours) / 2), 0, 1);
        return new((byte)(77 + 178 * amount), (byte)(95 + 160 * amount), (byte)(142 + 113 * amount));
    }
}

public static class PrototypeTerrain
{
    public const int Size = 32;
    public const int DisplaySize = Size * 2;

    public static Rgb MapColor(TerrainType terrain) => terrain switch
    {
        TerrainType.Grass => new(142, 173, 106),
        TerrainType.Forest => new(57, 110, 63),
        TerrainType.Rock => new(113, 118, 119),
        TerrainType.Water => new(54, 118, 156),
        _ => throw new ArgumentOutOfRangeException(nameof(terrain))
    };

    // Four original temporary pixel tiles, generated once per adapter.
    public static byte[] CreateRgba(TerrainType terrain)
    {
        var pixels = new byte[Size * Size * 4];
        var baseColor = MapColor(terrain);
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            int noise = (x * 19 + y * 31 + x * y * 7) % 17 - 8;
            var color = new Rgb((byte)(baseColor.Red + noise), (byte)(baseColor.Green + noise),
                (byte)(baseColor.Blue + noise));
            if (terrain == TerrainType.Grass && (x + 3 * y) % 37 == 0) color = new(115, 145, 84);
            if (terrain == TerrainType.Water && y % 8 == 3 && (x + y) % 12 < 7) color = new(88, 154, 183);
            if (terrain == TerrainType.Rock && (x / 8 + y / 6) % 3 == 0) color = new(94, 99, 101);
            if (terrain == TerrainType.Forest)
            {
                if (Math.Abs(x - 16) <= 2 && y >= 17 && y <= 27) color = new(116, 87, 53);
                if (Math.Abs(x - 16) + Math.Abs(y - 12) <= 11) color = new(30, 80, 46);
                if (Math.Abs(x - 14) + Math.Abs(y - 10) <= 7) color = new(76, 131, 65);
            }
            int offset = (y * Size + x) * 4;
            pixels[offset] = color.Red; pixels[offset + 1] = color.Green; pixels[offset + 2] = color.Blue;
            pixels[offset + 3] = 255;
        }
        return pixels;
    }
}

public static class PrototypeMap
{
    private const int Scale = 3;
    private const int Cells = 81;
    public const int Size = Cells * Scale;

    public static byte[] Render(World world)
    {
        var pixels = new byte[Size * Size * 4];
        var player = world.Position;
        int left = player.X - Cells / 2, top = player.Y - Cells / 2;
        for (int y = 0; y < Cells; y++)
        for (int x = 0; x < Cells; x++)
            Paint(x, y, world.TryGetTerrain(new(left + x, top + y, player.Z), out var type)
                ? PrototypeTerrain.MapColor(type) : new Rgb(19, 26, 29));

        foreach (var building in world.Buildings)
        {
            int x=building.X-left,y=building.Y-top;
            if (x>=0 && x<Cells && y>=0 && y<Cells && building.Z==player.Z)
                Paint(x,y,new Rgb(222,178,81));
        }
        foreach (var character in world.Characters)
        {
            int x = character.Value.X - left, y = character.Value.Y - top;
            if (x >= 0 && x < Cells && y >= 0 && y < Cells && character.Value.Z == player.Z)
                Paint(x, y, character.Key == World.PlayerId ? new(100, 188, 255) : new(222, 90, 75));
        }
        return pixels;

        void Paint(int cellX, int cellY, Rgb color)
        {
            for (int dy = 0; dy < Scale; dy++)
            for (int dx = 0; dx < Scale; dx++)
            {
                int offset = ((cellY * Scale + dy) * Size + cellX * Scale + dx) * 4;
                pixels[offset] = color.Red; pixels[offset + 1] = color.Green; pixels[offset + 2] = color.Blue;
                pixels[offset + 3] = 255;
            }
        }
    }
}
