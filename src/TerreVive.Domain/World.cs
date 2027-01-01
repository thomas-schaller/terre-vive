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
    private readonly TerrainMap? terrain;
    private readonly int explorationRadius;
    private readonly Dictionary<int, GridPosition> characters = new();
    private readonly HashSet<GridPosition> occupied = new();

    public int Width { get; }
    public int Height { get; }
    public int GeneratedCellCount => terrain?.Count ?? Width * Height;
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

    // The generated world has no predefined horizontal bounds.
    public World(GridPosition start, int seed, int initialSize = 32, int explorationRadius = 17,
        TerrainGenerationSettings? settings = null)
    {
        if (initialSize <= 0) throw new ArgumentOutOfRangeException(nameof(initialSize));
        if (explorationRadius < 1) throw new ArgumentOutOfRangeException(nameof(explorationRadius));
        if (start.Z != 0) throw new ArgumentException("Only surface exploration is supported", nameof(start));
        Width = Height = initialSize;
        obstacles = new();
        Characters = new ReadOnlyDictionary<int, GridPosition>(characters);
        terrain = new(seed, settings);
        this.explorationRadius = explorationRadius;

        // A small starting clearing guarantees the initial position and immediate exits.
        for (int y = start.Y - 2; y <= start.Y + 2; y++)
        for (int x = start.X - 2; x <= start.X + 2; x++)
            terrain.SeedGrass(new(x, y, 0));
        RevealAround(start);
        terrain.EnsureRectangle(0, 0, initialSize - 1, initialSize - 1, 0);
        characters.Add(PlayerId, start);
        occupied.Add(start);
    }

    public bool Contains(GridPosition p) => p.Z == 0 &&
        (terrain is not null || p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height);

    public bool TryGetTerrain(GridPosition p, out TerrainType type)
    {
        type = default;
        if (!Contains(p)) return false;
        if (terrain is not null) return terrain.TryGet(p, out type);
        type = obstacles.Contains(p) ? TerrainType.Rock : TerrainType.Grass;
        return true;
    }

    public bool IsBlocked(GridPosition p) =>
        TryGetTerrain(p, out var type) && type is TerrainType.Rock or TerrainType.Water;

    public bool IsFree(GridPosition p) => TryGetTerrain(p, out var type) &&
        type is TerrainType.Grass or TerrainType.Forest && !occupied.Contains(p);

    private void RevealAround(GridPosition p) => terrain?.EnsureRectangle(
        p.X - explorationRadius, p.Y - explorationRadius,
        p.X + explorationRadius, p.Y + explorationRadius, p.Z);

    // Every character has already revealed a square around its previous position.
    // Moving one cell exposes only one new strip; existing cells never change.
    private void RevealAfterMove(GridPosition p, Direction direction)
    {
        if (terrain is null) return;
        int radius = explorationRadius;
        switch (direction)
        {
            case Direction.North:
                terrain.EnsureRectangle(p.X - radius, p.Y - radius, p.X + radius, p.Y - radius, p.Z);
                break;
            case Direction.South:
                terrain.EnsureRectangle(p.X - radius, p.Y + radius, p.X + radius, p.Y + radius, p.Z);
                break;
            case Direction.West:
                terrain.EnsureRectangle(p.X - radius, p.Y - radius, p.X - radius, p.Y + radius, p.Z);
                break;
            case Direction.East:
                terrain.EnsureRectangle(p.X + radius, p.Y - radius, p.X + radius, p.Y + radius, p.Z);
                break;
        }
    }

    public bool TryAddNpc(int id, GridPosition position)
    {
        if (id <= PlayerId || characters.ContainsKey(id) || !IsFree(position)) return false;
        characters.Add(id, position);
        occupied.Add(position);
        RevealAround(position);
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
        RevealAfterMove(to, direction);
        return true;
    }
}
