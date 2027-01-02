using System.Globalization;

namespace TerreVive.Application;

// Temporary, engine-independent diagnostic texture. The 5x7 pixel font avoids
// installing a font or a content pipeline solely for this comparative prototype.
public static class DiagnosticPanel
{
    public const int Width = 400;
    public const int Height = 252;
    public const int Margin = 12;
    private const int Scale = 2;
    private const int LineHeight = 18;

    private static readonly Dictionary<char, byte[]> Glyphs = new()
    {
        ['A'] = [14,17,17,31,17,17,17], ['B'] = [30,17,17,30,17,17,30],
        ['C'] = [14,17,16,16,16,17,14], ['D'] = [30,17,17,17,17,17,30],
        ['E'] = [31,16,16,30,16,16,31], ['F'] = [31,16,16,30,16,16,16],
        ['G'] = [14,17,16,23,17,17,14], ['H'] = [17,17,17,31,17,17,17],
        ['I'] = [14,4,4,4,4,4,14], ['J'] = [7,2,2,2,18,18,12],
        ['K'] = [17,18,20,24,20,18,17], ['L'] = [16,16,16,16,16,16,31],
        ['M'] = [17,27,21,21,17,17,17], ['N'] = [17,25,21,19,17,17,17],
        ['O'] = [14,17,17,17,17,17,14], ['P'] = [30,17,17,30,16,16,16],
        ['Q'] = [14,17,17,17,21,18,13], ['R'] = [30,17,17,30,20,18,17],
        ['S'] = [15,16,16,14,1,1,30], ['T'] = [31,4,4,4,4,4,4],
        ['U'] = [17,17,17,17,17,17,14], ['V'] = [17,17,17,17,17,10,4],
        ['W'] = [17,17,17,21,21,21,10], ['X'] = [17,17,10,4,10,17,17],
        ['Y'] = [17,17,10,4,4,4,4], ['Z'] = [31,1,2,4,8,16,31],
        ['0'] = [14,17,19,21,25,17,14], ['1'] = [4,12,4,4,4,4,14],
        ['2'] = [14,17,1,2,4,8,31], ['3'] = [30,1,1,14,1,1,30],
        ['4'] = [2,6,10,18,31,2,2], ['5'] = [31,16,16,30,1,1,30],
        ['6'] = [14,16,16,30,17,17,14], ['7'] = [31,1,2,4,8,8,8],
        ['8'] = [14,17,17,14,17,17,14], ['9'] = [14,17,17,15,1,1,14],
        ['.'] = [0,0,0,0,0,12,12], [':'] = [0,12,12,0,12,12,0],
        ['-'] = [0,0,0,31,0,0,0], ['/'] = [1,2,2,4,8,8,16],
        ['('] = [2,4,8,8,8,4,2], [')'] = [8,4,2,2,2,4,8]
    };

    public static byte[] Render(PrototypeSession session, DiagnosticSample sample, long workingSetBytes)
    {
        var pixels = new byte[Width * Height * 4];
        for (int i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = 23;
            pixels[i + 1] = 31;
            pixels[i + 2] = 29;
            pixels[i + 3] = 255;
        }

        string Format(double value, string format) => value.ToString(format, CultureInfo.InvariantCulture);
        string Cost(double? value) => value.HasValue ? Format(value.Value, "0.000") : "-";

        Write(pixels, "DIAGNOSTICS", Margin, Margin, 184, 220, 165);
        if (session.IsPaused) Right(pixels, "PAUSE", Margin, 240, 198, 108);
        Row(1, "FPS", Format(sample.FramesPerSecond, "0.0"));
        Row(2, "HEURE VIRTUELLE", session.VirtualTime);
        Row(3, "PNJ", (session.World.Characters.Count - (session.PlayerDead ? 0 : 1)).ToString(CultureInfo.InvariantCulture));
        Row(4, "TICKS/S", Format(sample.TicksPerSecond, "0.0"));
        Row(5, "TICK", session.TickCount.ToString(CultureInfo.InvariantCulture));
        Row(6, "MOYENNE (MS)", Cost(sample.MeanTickMilliseconds));
        Row(7, "MAXIMUM (MS)", Cost(sample.MaxTickMilliseconds));
        Row(8, "DERNIER (MS)", Cost(sample.LastTickMilliseconds));
        Row(9, "MEMOIRE RSS (MIO)", Format(workingSetBytes / 1048576.0, "0.0"));
        Row(10, "CELLULES", session.World.GeneratedCellCount.ToString(CultureInfo.InvariantCulture));
        Row(11, "POSITION", $"{session.World.Position.X}/{session.World.Position.Y}");
        Write(pixels, "F3 MASQUER", Margin, Margin + 12 * LineHeight, 160, 180, 171);
        return pixels;

        void Row(int index, string label, string value)
        {
            var y = Margin + index * LineHeight;
            Write(pixels, label, Margin, y, 190, 201, 190);
            Right(pixels, value, y, 240, 240, 240);
        }
    }

    private static void Right(byte[] pixels, string text, int y, byte red, byte green, byte blue) =>
        Write(pixels, text, Width - Margin - text.Length * 6 * Scale, y, red, green, blue);

    private static void Write(byte[] pixels, string text, int x, int y, byte red, byte green, byte blue) =>
        WriteText(pixels, Width, Height, text, x, y, red, green, blue);

    internal static void WriteText(byte[] pixels, int width, int height, string text,
        int x, int y, byte red, byte green, byte blue)
    {
        foreach (var character in text)
        {
            if (Glyphs.TryGetValue(character, out var glyph))
            {
                for (int row = 0; row < 7; row++)
                for (int column = 0; column < 5; column++)
                {
                    if ((glyph[row] & (1 << (4 - column))) == 0) continue;
                    for (int dy = 0; dy < Scale; dy++)
                    for (int dx = 0; dx < Scale; dx++)
                    {
                        int px = x + column * Scale + dx;
                        int py = y + row * Scale + dy;
                        if (px < 0 || px >= width || py < 0 || py >= height) continue;
                        int offset = (py * width + px) * 4;
                        pixels[offset] = red;
                        pixels[offset + 1] = green;
                        pixels[offset + 2] = blue;
                    }
                }
            }
            x += 6 * Scale;
        }
    }
}
