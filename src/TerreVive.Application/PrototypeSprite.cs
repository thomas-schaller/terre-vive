using TerreVive.Domain;

namespace TerreVive.Application;

public static class PrototypeSprite
{
    public const int Size = 22;
    public const int FrameCount = 4;
    public static byte[] CreateRgba(Direction direction = Direction.South, int frame = 0)
    {
        var bytes = new byte[Size * Size * 4];
        int step = frame == 1 ? -2 : frame == 3 ? 2 : 0;
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            // Rotate the walk pose, including feet, to face the chosen direction.
            (int u, int v) = direction switch
            {
                Direction.North => (Size - 1 - x, Size - 1 - y),
                Direction.East => (y, Size - 1 - x),
                Direction.West => (Size - 1 - y, x),
                _ => (x, y)
            };
            bool head = (u - 11) * (u - 11) + (v - 7) * (v - 7) <= 25;
            bool torso = u >= 6 && u <= 15 && v >= 9 && v <= 15;
            bool feet = (u >= 6 && u <= 9 && v >= 15 + step && v <= 19 + step) ||
                        (u >= 12 && u <= 15 && v >= 15 - step && v <= 19 - step);
            bool arms = (u >= 3 && u <= 5 && v >= 10 - step && v <= 14 - step) ||
                        (u >= 16 && u <= 18 && v >= 10 + step && v <= 14 + step);
            if (!head && !torso && !feet && !arms) continue;
            int index = (y * Size + x) * 4;
            byte shade = head ? (byte)255 : feet ? (byte)145 : (byte)220;
            if (head && v >= 8 && (u == 9 || u == 13)) shade = 75;
            bytes[index] = bytes[index + 1] = bytes[index + 2] = shade;
            bytes[index + 3] = 255;
        }
        return bytes;
    }
    public static byte[] CreateRgba(Facing facing,int frame)
    {
        var source=CreateRgba(Direction.South,frame);
        var result=new byte[source.Length];
        double angle=(int)facing*Math.PI/4, cos=Math.Cos(angle), sin=Math.Sin(angle);
        double center=(Size-1)/2.0;
        for(int y=0;y<Size;y++)
        for(int x=0;x<Size;x++)
        {
            int u=(int)Math.Round(center+(x-center)*cos+(y-center)*sin);
            int v=(int)Math.Round(center-(x-center)*sin+(y-center)*cos);
            if(u>=0 && u<Size && v>=0 && v<Size)
                Array.Copy(source,(v*Size+u)*4,result,(y*Size+x)*4,4);
        }
        return result;
    }

    // A distinct lying pose, not a rotated walking frame: head and body share
    // a horizontal axis, limbs are tucked and the visible eye is closed.
    public static byte[] CreateSleepingRgba()
    {
        var bytes=new byte[Size*Size*4];
        for(int y=0;y<Size;y++)
        for(int x=0;x<Size;x++)
        {
            bool head=(x-5)*(x-5)+(y-11)*(y-11)<=16;
            bool torso=x>=8 && x<=14 && y>=8 && y<=14;
            bool legs=x>=14 && x<=20 && (y>=9 && y<=10 || y>=12 && y<=13);
            bool arms=x>=9 && x<=13 && (y==7 || y==15);
            if(!head && !torso && !legs && !arms) continue;
            int index=(y*Size+x)*4;
            byte shade=head ? (byte)255 : legs ? (byte)145 : (byte)220;
            if(head && y==10 && x>=3 && x<=6) shade=75;
            bytes[index]=bytes[index+1]=bytes[index+2]=shade;
            bytes[index+3]=255;
        }
        return bytes;
    }
}
