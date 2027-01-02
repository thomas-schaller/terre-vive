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
    private readonly HashSet<GridPosition> buildings = new();
    private readonly Dictionary<GridPosition, List<PhysicalItem>> ground = new();
    private GridPosition lastPlayerPosition;

    public int Width { get; }
    public int Height { get; }
    public int GeneratedCellCount => terrain?.Count ?? Width * Height;
    public GridPosition Position => characters.GetValueOrDefault(PlayerId,lastPlayerPosition);
    public IReadOnlyDictionary<int, GridPosition> Characters { get; }
    public IEnumerable<GridPosition> Buildings => buildings;

    public World(int width, int height, GridPosition start, IEnumerable<GridPosition>? blocked = null)
    {
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        Width = width;
        Height = height;
        obstacles = new(blocked ?? Array.Empty<GridPosition>());
        Characters = new ReadOnlyDictionary<int, GridPosition>(characters);
        if (!IsFree(start)) throw new ArgumentException("Invalid start", nameof(start));
        characters.Add(PlayerId, start);
        lastPlayerPosition = start;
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

    public WorldSnapshot Capture() => new(Width,Height,explorationRadius,lastPlayerPosition,terrain?.Capture(),
        obstacles.ToArray(),buildings.ToArray(),characters.Select(pair=>new CharacterLocation(pair.Key,pair.Value)).ToArray(),
        ground.Select(pair=>new GroundSnapshot(pair.Key,pair.Value.Select(item=>new ItemSnapshot(item.Kind,item.Integrity)).ToArray())).ToArray());

    private World(WorldSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Width <= 0 || snapshot.Height <= 0 || snapshot.ExplorationRadius < 0 ||
            snapshot.Terrain is not null && snapshot.ExplorationRadius < 1)
            throw new ArgumentException("Invalid world dimensions");
        Width = snapshot.Width; Height = snapshot.Height; explorationRadius = snapshot.ExplorationRadius;
        lastPlayerPosition = snapshot.LastPlayerPosition;
        obstacles = new(snapshot.Obstacles);
        terrain = snapshot.Terrain is null ? null : TerrainMap.Restore(snapshot.Terrain);
        Characters = new ReadOnlyDictionary<int,GridPosition>(characters);
        foreach (var position in snapshot.Buildings)
            if (!TryPlaceBuilding(position)) throw new ArgumentException("Invalid building");
        foreach (var location in snapshot.Characters)
        {
            if (location.Id < 0 || !IsFree(location.Position) || !characters.TryAdd(location.Id,location.Position))
                throw new ArgumentException("Invalid character occupancy");
            occupied.Add(location.Position);
        }
        foreach (var pile in snapshot.Ground)
        {
            if (!TryGetTerrain(pile.Position,out _) || pile.Items.Length == 0 || ground.ContainsKey(pile.Position))
                throw new ArgumentException("Invalid ground pile");
            foreach (var item in pile.Items)
            {
                if (!Enum.IsDefined(item.Kind) || item.Integrity is < 0 or > 100) throw new ArgumentException("Invalid ground item");
                Place(pile.Position,new PhysicalItem(item.Kind,item.Integrity));
            }
        }
        if (!Contains(lastPlayerPosition)) throw new ArgumentException("Invalid last player position");
    }
    public static World Restore(WorldSnapshot snapshot) => new(snapshot);

    public bool IsBuilding(GridPosition position) => buildings.Contains(position);
    public bool TryPlaceBuilding(GridPosition position) =>
        IsFree(position) && TryGetTerrain(position,out var type) && type == TerrainType.Grass && buildings.Add(position);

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
        buildings.Contains(p) || TryGetTerrain(p, out var type) && type is TerrainType.Rock or TerrainType.Water;

    public bool IsFree(GridPosition p) => TryGetTerrain(p, out var type) &&
        type is TerrainType.Grass or TerrainType.Forest && !occupied.Contains(p) && !buildings.Contains(p);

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
        if (id == PlayerId) lastPlayerPosition = to;
        RevealAfterMove(to, direction);
        return true;
    }
    public bool IsAdjacent(int id, GridPosition target, bool diagonal = false)
    {
        if (!characters.TryGetValue(id,out var from) || from.Z != target.Z) return false;
        int dx = Math.Abs(from.X-target.X), dy = Math.Abs(from.Y-target.Y);
        return diagonal ? Math.Max(dx,dy) == 1 : dx+dy == 1;
    }

    public int? CharacterAt(GridPosition position)
    {
        if (!occupied.Contains(position)) return null;
        foreach (var pair in characters)
            if (pair.Value == position) return pair.Key;
        return null;
    }

    public bool CanExtract(int id, GridPosition target, ItemKind? tool) =>
        terrain is not null && IsAdjacent(id,target) && TryGetTerrain(target,out var type) &&
        (type == TerrainType.Forest && tool == ItemKind.Axe || type == TerrainType.Rock && tool == ItemKind.Pickaxe);

    public bool TryExtract(int id, GridPosition target, Inventory bag)
    {
        if (!CanExtract(id,target,bag.MainHand) || bag.MainIntegrity == 0) return false;
        TryGetTerrain(target,out var type);
        var item = type == TerrainType.Forest ? ItemKind.Wood : ItemKind.Stone;
        if (!bag.TryAdd(item)) return false;
        terrain!.ReplaceWithGrass(target);
        bag.WearMain();
        return true;
    }

    public bool HasGroundItems(GridPosition position) => ground.ContainsKey(position);
    private void Place(GridPosition position, PhysicalItem item)
    {
        if (!ground.TryGetValue(position,out var pile)) ground[position] = pile = new();
        pile.Add(item);
    }
    public bool TryDrop(int id, Inventory bag, ItemKind item)
    {
        if (!characters.TryGetValue(id,out var position) || !bag.TryTake(item,out var physical)) return false;
        Place(position,physical);
        return true;
    }
    public bool TryPickup(int id, Inventory bag)
    {
        if (!characters.TryGetValue(id,out var position) || !ground.TryGetValue(position,out var pile)) return false;
        for (int i=0;i<pile.Count;i++)
        {
            if (!bag.TryAdd(pile[i])) continue;
            pile.RemoveAt(i);
            if (pile.Count == 0) ground.Remove(position);
            return true;
        }
        return false;
    }
    public void RemoveDead(int id, Inventory bag)
    {
        if (!characters.Remove(id,out var position)) return;
        occupied.Remove(position);
        foreach (var entry in bag.Drain()) Place(position,entry);
    }
}
