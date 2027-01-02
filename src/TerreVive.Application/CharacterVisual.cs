namespace TerreVive.Application;

// Faction identity is independent from transient character states.
public readonly record struct CharacterVisual(Rgb Tint,bool Sleeping,bool ThreatMarker)
{
    public static CharacterVisual For(bool isPlayer,int? factionId,bool sleeping,bool threatened)
    {
        var tint=isPlayer ? new Rgb(82,127,206) : factionId switch
        {
            1=>new Rgb(215,180,85),
            2=>new Rgb(98,182,117),
            3=>new Rgb(198,111,164),
            _=>new Rgb(220,160,81)
        };
        return new(tint,sleeping,threatened && !sleeping);
    }
}

public static class SleepIndicator
{
    public const int Width=26;
    public const int Height=18;
    public const int FrameCount=3;
    private const int TicksPerFrame=30;

    // Presentation only; phase staggered per character, frozen with the simulation.
    public static int FrameAt(long tick,int characterId) =>
        (int)((tick/TicksPerFrame+characterId%FrameCount)%FrameCount);

    public static byte[] CreateRgba(int frame)
    {
        if (frame<0 || frame>=FrameCount) throw new ArgumentOutOfRangeException(nameof(frame));
        var glyph=new bool[Width*Height];
        void Z(int x,int y,int size)
        {
            for(int i=0;i<size;i++)
            {
                glyph[y*Width+x+i]=true;
                glyph[(y+size-1)*Width+x+i]=true;
                glyph[(y+i)*Width+x+size-1-i]=true;
            }
        }
        Z(2,9,7);
        if(frame>=1) Z(12,5,5);
        if(frame>=2) Z(21,1,4);

        // Dark one-pixel outline and white strokes, readable on light and dark terrain.
        var pixels=new byte[Width*Height*4];
        for(int y=0;y<Height;y++)
        for(int x=0;x<Width;x++)
        {
            int index=(y*Width+x)*4;
            if(glyph[y*Width+x])
            {
                pixels[index]=pixels[index+1]=pixels[index+2]=pixels[index+3]=255;
            }
            else
            {
                for(int dy=-1;dy<=1;dy++)
                for(int dx=-1;dx<=1;dx++)
                {
                    int nx=x+dx,ny=y+dy;
                    if(nx>=0 && nx<Width && ny>=0 && ny<Height && glyph[ny*Width+nx])
                        pixels[index+3]=255;
                }
            }
        }
        return pixels;
    }
}
