using TerreVive.Domain;

namespace TerreVive.Application;

// Small, distinct silhouettes. Transparent pixels leave the faction visible.
public static class EquipmentSprite
{
    public const int Size=12;
    public static byte[] CreateRgba(ItemKind item)
    {
        string[] mask=item switch
        {
            ItemKind.Axe => ["............","...MMMMMM...","...MMMMMM...","....MMMMM...",".....WW.....",".....WW.....",".....WW.....",".....WW.....",".....WW.....",".....WW.....","......W.....","............"],
            ItemKind.Pickaxe => ["............","...MMMMMM...","..MM.WW.MM..",".MM..WW..MM.",".....WW.....",".....WW.....",".....WW.....",".....WW.....",".....WW.....",".....WW.....","......W.....","............"],
            ItemKind.Sword => [".....M......",".....MM.....",".....MM.....",".....MM.....",".....MM.....",".....MM.....",".....MM.....","..WWWWWWW...",".....WW.....",".....WW.....",".....MM.....","............"],
            ItemKind.Shield => ["............","..MMMMMMMM..",".MWWWWWWWWM.",".MWBBBBBBWM.",".MWBBBBBBWM.",".MWBBMMBBWM.",".MWBBMMBBWM.",".MWBBBBBBWM.","..MWBBBBWM..","...MWBBWM...","....MWWM....",".....MM....."],
            _ => throw new ArgumentOutOfRangeException(nameof(item))
        };
        var pixels=new byte[Size*Size*4];
        for(int y=0;y<Size;y++)
        for(int x=0;x<Size;x++)
        {
            var c=mask[y][x];
            if(c=='.') continue;
            (byte r,byte g,byte b)=c switch
            {
                'M' => ((byte)214,(byte)215,(byte)202),
                'W' => ((byte)129,(byte)80,(byte)41),
                _ => ((byte)70,(byte)115,(byte)160)
            };
            int index=(y*Size+x)*4;
            pixels[index]=r; pixels[index+1]=g; pixels[index+2]=b; pixels[index+3]=255;
        }
        return pixels;
    }
}
