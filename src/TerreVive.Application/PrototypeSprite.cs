namespace TerreVive.Application;

// Small temporary RGBA sprite, independent of graphics engines.
public static class PrototypeSprite
{
    public const int Size = 22;
    public static byte[] CreateRgba()
    {
        var bytes = new byte[Size * Size * 4];
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            double dx = x + 0.5 - Size / 2.0;
            double dy = y + 0.5 - Size / 2.0;
            var index = (y * Size + x) * 4;
            if (dx * dx + dy * dy > Size * Size / 4.0) continue;
            bytes[index] = bytes[index + 1] = bytes[index + 2] = bytes[index + 3] = 255;
        }
        return bytes;
    }
}
