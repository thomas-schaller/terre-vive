using TerreVive.Application;

var settings = BenchmarkSettings.FromEnvironment()
    ?? throw new ArgumentException("Set TERRE_VIVE_BENCHMARK_OUTPUT to a JSON result path.");
BenchmarkRecorder.RunHeadless(settings, PrototypeSession.FromEnvironment());
