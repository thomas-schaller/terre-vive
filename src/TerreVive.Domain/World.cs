using System.Collections.ObjectModel;

namespace TerreVive.Domain;

public readonly record struct GridPosition(int X, int Y, int Z)
{
    public GridPosition Step(Direction direction) => direction switch
    {
        Direction.North => this with { Y = Y - 1 },
        Direction.South => this with { Y = Y + 1 },
        Direction.West => this with { X = X - 1 },
        Direction.East => this with { X = X + 1 },
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}

public enum Direction { North, South, West, East }

public sealed class World
{
    public const int PlayerId = 0;
    private readonly HashSet<GridPosition> obstacles;
    private readonly Dictionary<int, GridPosition> characters = new();
    private readonly HashSet<GridPosition> occupied = new();

    public int Width { get; }
    public int Height { get; }
    public GridPosition Position => characters[PlayerId];
    public IReadOnlyDictionary<int, GridPosition> Characters { get; }

    public World(int width, int height, GridPosition start, IEnumerable<GridPosition>? blocked = null)
    {
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        Width = width;
        Height = height;
        obstacles = new(blocked ?? Array.Empty<GridPosition>());
        Characters = new ReadOnlyDictionary<int, GridPosition>(characters);
        if (!IsFree(start)) throw new ArgumentException("Invalid start", nameof(start));
        characters.Add(PlayerId, start);
        occupied.Add(start);
    }

    public bool Contains(GridPosition p) => p.Z == 0 && p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;
    public bool IsBlocked(GridPosition p) => obstacles.Contains(p);
    public bool IsFree(GridPosition p) => Contains(p) && !IsBlocked(p) && !occupied.Contains(p);

    public bool TryAddNpc(int id, GridPosition position)
    {
        if (id <= PlayerId || characters.ContainsKey(id) || !IsFree(position)) return false;
        characters.Add(id, position);
        occupied.Add(position);
        return true;
    }

    public bool TryMove(Direction direction) => TryMove(PlayerId, direction);

    public bool TryMove(int id, Direction direction)
    {
        if (!characters.TryGetValue(id, out var from)) return false;
        var to = from.Step(direction);
        if (!IsFree(to)) return false;
        occupied.Remove(from);
        occupied.Add(to);
        characters[id] = to;
        return true;
    }
}
