namespace TerreVive.Application;

public readonly record struct DiagnosticSample(
    double FramesPerSecond,
    double TicksPerSecond,
    double? MeanTickMilliseconds,
    double? MaxTickMilliseconds,
    double? LastTickMilliseconds);

public sealed class DiagnosticMeasurements
{
    private int frames;
    private int ticks;
    private double sum;
    private double maximum;
    private double last;

    public event Action<double>? TickRecorded;

    public void RecordFrame() => frames++;

    public void RecordTick(double milliseconds)
    {
        ticks++;
        sum += milliseconds;
        maximum = Math.Max(maximum, milliseconds);
        last = milliseconds;
        TickRecorded?.Invoke(milliseconds);
    }

    public DiagnosticSample TakeSample(double elapsedSeconds)
    {
        if (!double.IsFinite(elapsedSeconds) || elapsedSeconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));

        var sample = new DiagnosticSample(frames / elapsedSeconds, ticks / elapsedSeconds,
            ticks == 0 ? null : sum / ticks,
            ticks == 0 ? null : maximum,
            ticks == 0 ? null : last);
        frames = ticks = 0;
        sum = maximum = last = 0;
        return sample;
    }
}
