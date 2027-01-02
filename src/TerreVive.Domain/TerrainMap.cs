namespace TerreVive.Domain;

public enum TerrainType { Grass, Forest, Rock, Water }

// Experimental weights, not final game-design rules.
public sealed record TerrainGenerationSettings(
    int Grass = 65, int Forest = 20, int Rock = 10, int Water = 5, int NeighbourBonus = 15);

public sealed class TerrainMap
{
    private readonly Dictionary<GridPosition, TerrainType> cells = new();
    private DeterministicRandom random;
    private readonly TerrainGenerationSettings settings;

    public int Count => cells.Count;

    public TerrainMap(int seed, TerrainGenerationSettings? settings = null)
    {
        random = new(seed);
        this.settings = settings ?? new();
        if (this.settings.Grass < 0 || this.settings.Forest < 0 ||
            this.settings.Rock < 0 || this.settings.Water < 0 || this.settings.NeighbourBonus < 0 ||
            (long)this.settings.Grass + this.settings.Forest + this.settings.Rock + this.settings.Water <= 0 ||
            (long)this.settings.Grass + this.settings.Forest + this.settings.Rock + this.settings.Water +
            8L * this.settings.NeighbourBonus > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(settings));
    }

    public TerrainSnapshot Capture() => new(settings,random.State,cells.Select(pair=>new TerrainCellSnapshot(pair.Key,pair.Value)).ToArray());

    public static TerrainMap Restore(TerrainSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(snapshot.Settings);
        ArgumentNullException.ThrowIfNull(snapshot.Cells);
        var map = new TerrainMap(0,snapshot.Settings) { random = DeterministicRandom.Restore(snapshot.RandomState) };
        foreach (var cell in snapshot.Cells)
        {
            if (!Enum.IsDefined(cell.Type) || !map.cells.TryAdd(cell.Position,cell.Type))
                throw new ArgumentException("Invalid terrain cell");
        }
        return map;
    }

    public bool TryGet(GridPosition position, out TerrainType terrain) => cells.TryGetValue(position, out terrain);

    public int[] WeightsAt(GridPosition position)
    {
        var weights = new[] { settings.Grass, settings.Forest, settings.Rock, settings.Water };
        for (int dy = -1; dy <= 1; dy++)
        for (int dx = -1; dx <= 1; dx++)
        {
            if (dx == 0 && dy == 0) continue;
            if (cells.TryGetValue(position with { X = position.X + dx, Y = position.Y + dy }, out var neighbour))
                weights[(int)neighbour] += settings.NeighbourBonus;
        }
        return weights;
    }

    public TerrainType Ensure(GridPosition position)
    {
        if (cells.TryGetValue(position, out var existing)) return existing;
        var weights = WeightsAt(position);
        int draw = random.Next(weights.Sum());
        for (int i = 0; i < weights.Length; i++)
        {
            if (draw < weights[i])
            {
                var terrain = (TerrainType)i;
                cells.Add(position, terrain);
                return terrain;
            }
            draw -= weights[i];
        }
        throw new InvalidOperationException("Invalid terrain weights");
    }

    internal void ReplaceWithGrass(GridPosition position) => cells[position] = TerrainType.Grass;

    internal void SeedGrass(GridPosition position) => cells.TryAdd(position, TerrainType.Grass);

    internal void EnsureRectangle(int left, int top, int right, int bottom, int z)
    {
        for (int y = top; y <= bottom; y++)
        for (int x = left; x <= right; x++)
            Ensure(new(x, y, z));
    }
}
