namespace TerreVive.Domain;

public static class Pathfinder
{
    private static readonly Direction[] Directions = Enum.GetValues<Direction>();

    public static Direction[]? Find(World world, int id, GridPosition goal, int maxExpanded = int.MaxValue)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxExpanded);
        var start = world.Characters[id];
        if (start == goal) return [];
        if (!world.IsFree(goal)) return null;

        var frontier = new PriorityQueue<(GridPosition Position, int Cost), (int Score, int Order)>();
        var costs = new Dictionary<GridPosition, int> { [start] = 0 };
        var parents = new Dictionary<GridPosition, (GridPosition Previous, Direction Direction)>();
        var order = 0;
        frontier.Enqueue((start, 0), (Distance(start, goal), order++));

        int expanded = 0;
        while (frontier.TryDequeue(out var current, out _))
        {
            if (costs[current.Position] != current.Cost) continue;
            if (current.Position == goal)
            {
                var path = new List<Direction>();
                var position = goal;
                while (position != start)
                {
                    var parent = parents[position];
                    path.Add(parent.Direction);
                    position = parent.Previous;
                }
                path.Reverse();
                return path.ToArray();
            }

            if (++expanded >= maxExpanded) return null;
            foreach (var direction in Directions)
            {
                var next = current.Position.Step(direction);
                if (!world.IsFree(next)) continue;
                var cost = current.Cost + 1;
                if (costs.TryGetValue(next, out var previousCost) && previousCost <= cost) continue;
                costs[next] = cost;
                parents[next] = (current.Position, direction);
                frontier.Enqueue((next, cost), (cost + Distance(next, goal), order++));
            }
        }
        return null;
    }

    private static int Distance(GridPosition a, GridPosition b) =>
        Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
