using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TerreVive.Application;

public sealed record BenchmarkStatistics(int Count, double? MeanMilliseconds, double? P50Milliseconds,
    double? P95Milliseconds, double? P99Milliseconds, double? MaxMilliseconds)
{
    public static BenchmarkStatistics From(IReadOnlyList<double> values)
    {
        if (values.Count == 0) return new(0, null, null, null, null, null);
        var sorted = values.Order().ToArray();
        double Rank(double percentile) => sorted[(int)Math.Ceiling(percentile * sorted.Length) - 1];
        return new(sorted.Length, sorted.Average(), Rank(0.5), Rank(0.95), Rank(0.99), sorted[^1]);
    }
}

public sealed record BenchmarkSettings(string OutputPath, int WarmupSeconds, int DurationSeconds, bool Vsync)
{
    public static BenchmarkSettings? FromEnvironment()
    {
        var path = Environment.GetEnvironmentVariable("TERRE_VIVE_BENCHMARK_OUTPUT");
        if (string.IsNullOrWhiteSpace(path)) return null;
        return new(Path.GetFullPath(path), ReadInt("TERRE_VIVE_BENCHMARK_WARMUP", 10, 0, 120),
            ReadInt("TERRE_VIVE_BENCHMARK_DURATION", 30, 1, 300),
            ReadInt("TERRE_VIVE_BENCHMARK_VSYNC", 0, 0, 1) == 1);
    }

    private static int ReadInt(string name, int fallback, int min, int max)
    {
        var raw = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(raw)) return fallback;
        if (!int.TryParse(raw, out int value) || value < min || value > max)
            throw new ArgumentException($"{name} must be between {min} and {max}.");
        return value;
    }
}

// One instance per process/run; rendering adapters only supply frame boundaries.
public sealed class BenchmarkRecorder : IDisposable
{
    private readonly BenchmarkSettings settings;
    private readonly string engine;
    private readonly string engineVersion;
    private readonly PrototypeSession session;
    private readonly Process process = Process.GetCurrentProcess();
    private readonly List<double> frames = new();
    private readonly List<double> ticks = new();
    private readonly long warmupStart = Stopwatch.GetTimestamp();
    private long started, previousFrame, initialTick, allocatedStart;
    private int initialCells, memorySamples;
    private double cpuStart, memorySum, memoryPeak, lastMemoryTime;
    private int[] initialCollections = [];
    private bool measuring, completed;

    public BenchmarkRecorder(BenchmarkSettings settings, string engine, string engineVersion, PrototypeSession session)
    {
        this.settings = settings;
        this.engine = engine;
        this.engineVersion = engineVersion;
        this.session = session;
    }

    // True when a complete JSON result has been written and the game can exit.
    public bool ObserveFrame(int width, int height)
    {
        if (completed) return true;
        if (!measuring)
        {
            if (Stopwatch.GetElapsedTime(warmupStart).TotalSeconds >= settings.WarmupSeconds) Begin();
            return false;
        }
        var now = Stopwatch.GetTimestamp();
        frames.Add(Stopwatch.GetElapsedTime(previousFrame, now).TotalMilliseconds);
        previousFrame = now;
        double elapsed = Stopwatch.GetElapsedTime(started, now).TotalSeconds;
        PollMemory(elapsed);
        if (elapsed < settings.DurationSeconds) return false;
        Finish(width, height);
        return true;
    }

    public static void RunHeadless(BenchmarkSettings settings, PrototypeSession session)
    {
        using var recorder = new BenchmarkRecorder(settings, "headless", Environment.Version.ToString(), session);
        for (int i = 0; i < settings.WarmupSeconds * PrototypeSession.TicksPerSecond; i++) session.Tick(null);
        recorder.Begin();
        for (int i = 0; i < settings.DurationSeconds * PrototypeSession.TicksPerSecond; i++)
        {
            session.Tick(null);
            recorder.PollMemory(Stopwatch.GetElapsedTime(recorder.started).TotalSeconds);
        }
        recorder.Finish(0, 0);
    }

    private void Begin()
    {
        initialTick = session.TickCount;
        initialCells = session.World.GeneratedCellCount;
        initialCollections = Enumerable.Range(0, 3).Select(GC.CollectionCount).ToArray();
        allocatedStart = GC.GetTotalAllocatedBytes();
        process.Refresh();
        cpuStart = process.TotalProcessorTime.TotalSeconds;
        ReadMemory();
        started = previousFrame = Stopwatch.GetTimestamp();
        measuring = true;
        session.Measurements.TickRecorded += RecordTick;
    }

    private void RecordTick(double milliseconds) => ticks.Add(milliseconds);

    private void PollMemory(double elapsed)
    {
        if (elapsed - lastMemoryTime < 1) return;
        process.Refresh();
        ReadMemory();
        lastMemoryTime = elapsed;
    }

    private void ReadMemory()
    {
        double mib = process.WorkingSet64 / 1048576.0;
        memorySum += mib;
        memoryPeak = Math.Max(memoryPeak, mib);
        memorySamples++;
    }

    private void Finish(int width, int height)
    {
        session.Measurements.TickRecorded -= RecordTick;
        double elapsed = Stopwatch.GetElapsedTime(started).TotalSeconds;
        long allocated = GC.GetTotalAllocatedBytes() - allocatedStart;
        var collections = Enumerable.Range(0, 3).Select(i => GC.CollectionCount(i) - initialCollections[i]).ToArray();
        process.Refresh();
        double cpu = (process.TotalProcessorTime.TotalSeconds - cpuStart) / elapsed * 100;
        ReadMemory();
        long executedTicks = session.TickCount - initialTick;
        bool headless = engine == "headless";
        var result = new
        {
            schemaVersion = 1, engine, engineVersion,
            utc = DateTimeOffset.UtcNow, os = RuntimeInformation.OSDescription,
            architecture = RuntimeInformation.ProcessArchitecture.ToString(),
            runtime = RuntimeInformation.FrameworkDescription, logicalProcessors = Environment.ProcessorCount,
#if DEBUG
            configuration = "Debug",
#else
            configuration = "Release",
#endif
            npcCount = session.World.Characters.Count - 1, seed = PrototypeSession.DefaultSeed,
            scenario = "stationary-player-autonomous-npcs",
            width, height, vsync = headless ? (bool?)null : settings.Vsync,
            warmupSeconds = settings.WarmupSeconds, requestedSeconds = settings.DurationSeconds,
            elapsedSeconds = elapsed, startTick = initialTick, endTick = session.TickCount, executedTicks,
            framesPerSecond = headless ? (double?)null : frames.Count / elapsed,
            ticksPerSecond = executedTicks / elapsed,
            targetTicksPerSecond = PrototypeSession.TicksPerSecond,
            tickDeficit = headless ? (double?)null : Math.Max(0, elapsed * PrototypeSession.TicksPerSecond - executedTicks),
            frameLatency = BenchmarkStatistics.From(frames), tickLatency = BenchmarkStatistics.From(ticks),
            cpuPercentOneCore = cpu,
            meanRssMiB = memorySum / memorySamples, peakSampledRssMiB = memoryPeak,
            allocatedManagedBytes = allocated, gcCollections = collections,
            generatedCellsStart = initialCells, generatedCellsEnd = session.World.GeneratedCellCount,
            positionSignature = PositionSignature(session)
        };
        var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(settings.OutputPath))!);
        var temporary = settings.OutputPath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(result, options));
        File.Move(temporary, settings.OutputPath, overwrite: true);
        completed = true;
        Console.WriteLine($"Benchmark result: {settings.OutputPath}");
    }

    // Observable position fingerprint, not a full serialized simulation or RNG state.
    public static string PositionSignature(PrototypeSession session)
    {
        var builder = new StringBuilder();
        builder.Append(session.TickCount.ToString(CultureInfo.InvariantCulture)).Append(';');
        foreach (var character in session.World.Characters.OrderBy(pair => pair.Key))
        {
            var p = character.Value;
            builder.Append(FormattableString.Invariant($"{character.Key}:{p.X},{p.Y},{p.Z};"));
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(builder.ToString())));
    }

    public void Dispose()
    {
        session.Measurements.TickRecorded -= RecordTick;
        process.Dispose();
    }
}
