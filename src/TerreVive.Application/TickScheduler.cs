namespace TerreVive.Application;

public sealed class TickScheduler
{
    private readonly List<(int Period, int Phase, Action<long> Run)> systems = new();
    public long TickCount { get; private set; }

    public void Register(int period, Action<long> run, int phase = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(period);
        ArgumentNullException.ThrowIfNull(run);
        if (phase < 0 || phase >= period) throw new ArgumentOutOfRangeException(nameof(phase));
        systems.Add((period, phase, run));
    }

    public void Tick()
    {
        TickCount++;
        foreach (var system in systems)
            if (TickCount % system.Period == system.Phase)
                system.Run(TickCount);
    }
}
