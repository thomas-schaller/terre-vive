using TerreVive.Application;
using Xunit;

namespace TerreVive.Application.Tests;

public class DiagnosticMeasurementsTests
{
    [Fact]
    public void ReportsRealRatesAndTickCosts()
    {
        var measurements = new DiagnosticMeasurements();
        measurements.RecordFrame();
        measurements.RecordFrame();
        measurements.RecordTick(1);
        measurements.RecordTick(5);
        measurements.RecordTick(3);

        var sample = measurements.TakeSample(0.5);
        Assert.Equal(4, sample.FramesPerSecond);
        Assert.Equal(6, sample.TicksPerSecond);
        Assert.Equal(3, sample.MeanTickMilliseconds);
        Assert.Equal(5, sample.MaxTickMilliseconds);
        Assert.Equal(3, sample.LastTickMilliseconds);
    }

    [Fact]
    public void NextWindowDoesNotReusePreviousTicks()
    {
        var measurements = new DiagnosticMeasurements();
        measurements.RecordTick(8);
        measurements.TakeSample(0.5);
        measurements.RecordFrame();

        var paused = measurements.TakeSample(0.5);
        Assert.Equal(2, paused.FramesPerSecond);
        Assert.Equal(0, paused.TicksPerSecond);
        Assert.Null(paused.MeanTickMilliseconds);
        Assert.Null(paused.MaxTickMilliseconds);
        Assert.Null(paused.LastTickMilliseconds);
    }

    [Fact]
    public void SessionRecordsExecutedTicksOnly()
    {
        var session = new PrototypeSession();
        session.Advance(0.5, null);
        session.IsPaused = true;
        session.Advance(0.5, null);
        var sample = session.Measurements.TakeSample(1);
        Assert.Equal(30, sample.TicksPerSecond);
        Assert.NotNull(sample.MeanTickMilliseconds);
        Assert.True(sample.MaxTickMilliseconds >= sample.MeanTickMilliseconds);
        Assert.Equal(0, session.Measurements.TakeSample(1).TicksPerSecond);
    }

    [Fact]
    public void PanelProducesOpaqueTextureOfExpectedSize()
    {
        var session = new PrototypeSession(10);
        var pixels = DiagnosticPanel.Render(session, default, 128 * 1024 * 1024);
        Assert.Equal(DiagnosticPanel.Width * DiagnosticPanel.Height * 4, pixels.Length);
        Assert.True(Enumerable.Range(0, pixels.Length / 4).All(i => pixels[i * 4 + 3] == 255));
        Assert.Contains((byte)240, pixels);
    }
}
