namespace TerreVive.Domain;

// Facing is independent of cardinal movement and persisted with the actor.
public enum Facing { South, SouthWest, West, NorthWest, North, NorthEast, East, SouthEast }

public static class FacingExtensions
{
    public static (int X,int Y) Offset(this Facing facing) => facing switch
    {
        Facing.South => (0,1), Facing.SouthWest => (-1,1),
        Facing.West => (-1,0), Facing.NorthWest => (-1,-1),
        Facing.North => (0,-1), Facing.NorthEast => (1,-1),
        Facing.East => (1,0), Facing.SouthEast => (1,1),
        _ => throw new ArgumentOutOfRangeException(nameof(facing))
    };

    public static Facing FromOffset(int x,int y) => (Math.Sign(x),Math.Sign(y)) switch
    {
        (0,1) => Facing.South, (-1,1) => Facing.SouthWest, (-1,0) => Facing.West,
        (-1,-1) => Facing.NorthWest, (0,-1) => Facing.North, (1,-1) => Facing.NorthEast,
        (1,0) => Facing.East, (1,1) => Facing.SouthEast,
        _ => throw new ArgumentException("A facing needs a non-zero direction")
    };

    public static Facing ToFacing(this Direction direction) => direction switch
    {
        Direction.North => Facing.North, Direction.South => Facing.South,
        Direction.West => Facing.West, Direction.East => Facing.East,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public static GridPosition Step(this GridPosition position,Facing facing)
    {
        var (x,y)=facing.Offset();
        return position with { X=position.X+x,Y=position.Y+y };
    }
}
