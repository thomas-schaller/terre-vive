using System.Diagnostics;
using TerreVive.Domain;

namespace TerreVive.Application;

public sealed class PrototypeSession
{
    public const int TicksPerSecond = 60;
    public const int MovePeriod = 12;
    public const int DefaultDecisionPeriod = 30;

    private readonly TickScheduler scheduler = new();
    private readonly Random random;
    private readonly Dictionary<int, Queue<Direction>> paths = new();
    private readonly Dictionary<int, (GridPosition From, long Tick)> movements = new();
    private readonly int npcCount;
    private readonly int movementPeriod;
    private Direction? input;
    private double pendingTicks;
    private double accumulatedMilliseconds;
    private int measuredTicks;

    public World World { get; }
    public long TickCount => scheduler.TickCount;
    public bool IsPaused { get; set; }
    public double MeanTickMilliseconds { get; private set; }
    public double LastTickMilliseconds { get; private set; }
    public string VirtualTime
    {
        get
        {
            var seconds = (TickCount % 86400 + 7 * 3600) % 86400;
            return $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
        }
    }

    public PrototypeSession(int npcCount = 0, int seed = 42, int movementPeriod = MovePeriod,
        int decisionPeriod = DefaultDecisionPeriod)
    {
        if (npcCount < 0 || npcCount > 1000) throw new ArgumentOutOfRangeException(nameof(npcCount));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movementPeriod);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(decisionPeriod);
        this.npcCount = npcCount;
        this.movementPeriod = movementPeriod;
        random = new(seed);

        int size = npcCount <= 100 ? 32 : npcCount <= 500 ? 64 : 96;
        World = new(size, size, new(8, 8, 0),
            Enumerable.Range(4, 20).Where(y => y != 10 && y != 17).Select(y => new GridPosition(15, y, 0))
            .Concat(Enumerable.Range(3, 9).Select(x => new GridPosition(x, 12, 0))));
        SpawnNpcs();

        // Movement has a stable order: player, then NPCs by identifier.
        scheduler.Register(movementPeriod, MoveCharacters);
        // Spread decisions across ticks, one group per phase.
        for (int phase = 0; phase < Math.Min(npcCount, decisionPeriod); phase++)
        {
            int group = phase;
            scheduler.Register(decisionPeriod, _ => Decide(group, decisionPeriod), group);
        }
    }

    public static PrototypeSession FromEnvironment()
    {
        var value = Environment.GetEnvironmentVariable("TERRE_VIVE_NPCS");
        if (string.IsNullOrWhiteSpace(value)) return new(10);
        if (!int.TryParse(value, out var count) || count < 0 || count > 1000)
            throw new ArgumentException("TERRE_VIVE_NPCS must be an integer from 0 to 1000.");
        return new(count);
    }

    private void SpawnNpcs()
    {
        var cells = new List<GridPosition>();
        for (int y = 0; y < World.Height; y++)
        for (int x = 0; x < World.Width; x++)
        {
            var p = new GridPosition(x, y, 0);
            if (World.IsFree(p) && Math.Abs(x - 8) + Math.Abs(y - 8) > 2) cells.Add(p);
        }
        for (int i = 0; i < npcCount; i++)
        {
            int index = random.Next(i, cells.Count);
            (cells[i], cells[index]) = (cells[index], cells[i]);
            World.TryAddNpc(i + 1, cells[i]);
            paths.Add(i + 1, new());
        }
    }

    public void Advance(double elapsedSeconds, Direction? direction)
    {
        if (!double.IsFinite(elapsedSeconds) || elapsedSeconds < 0)
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
        if (IsPaused) return;
        pendingTicks += elapsedSeconds * TicksPerSecond;
        while (pendingTicks >= 1 - 1e-9)
        {
            pendingTicks = Math.Max(0, pendingTicks - 1);
            Tick(direction);
        }
    }

    public void Tick(Direction? direction)
    {
        if (IsPaused) return;
        input = direction;
        var start = Stopwatch.GetTimestamp();
        scheduler.Tick();
        LastTickMilliseconds = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        accumulatedMilliseconds += LastTickMilliseconds;
        if (++measuredTicks == TicksPerSecond)
        {
            MeanTickMilliseconds = accumulatedMilliseconds / measuredTicks;
            measuredTicks = 0;
            accumulatedMilliseconds = 0;
        }
    }

    private void MoveCharacters(long tick)
    {
        if (input is Direction direction) Move(World.PlayerId, direction, tick);
        for (int id = 1; id <= npcCount; id++)
        {
            var path = paths[id];
            if (path.Count == 0) continue;
            if (Move(id, path.Peek(), tick)) path.Dequeue();
            else path.Clear();
        }
    }

    private bool Move(int id, Direction direction, long tick)
    {
        var from = World.Characters[id];
        if (!World.TryMove(id, direction)) return false;
        movements[id] = (from, tick);
        return true;
    }

    private void Decide(int group, int period)
    {
        for (int id = group + 1; id <= npcCount; id += period)
        {
            if (paths[id].Count > 0) continue;
            var from = World.Characters[id];
            var goal = new GridPosition(
                Math.Clamp(from.X + random.Next(-8, 9), 0, World.Width - 1),
                Math.Clamp(from.Y + random.Next(-8, 9), 0, World.Height - 1), 0);
            var path = Pathfinder.Find(World, id, goal);
            if (path is { Length: > 0 }) paths[id] = new(path);
        }
    }

    // Presentation-only coordinates, in cells; logical occupancy remains discrete.
    public (float X, float Y) VisualPosition(int id)
    {
        var to = World.Characters[id];
        if (!movements.TryGetValue(id, out var move)) return (to.X, to.Y);
        var progress = (float)Math.Clamp((TickCount - move.Tick + pendingTicks) / movementPeriod, 0, 1);
        return (move.From.X + (to.X - move.From.X) * progress,
                move.From.Y + (to.Y - move.From.Y) * progress);
    }

    public string Diagnostics(double fps) =>
        $"FPS {fps:0} | {VirtualTime} | NPCs {npcCount} | Tick {TickCount} | Mean {MeanTickMilliseconds:0.000} ms | Last {LastTickMilliseconds:0.000} ms"
        + (IsPaused ? " | PAUSED" : "");
}
