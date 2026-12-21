using Serilog;
using Serilog.Events;

namespace DevTrack.Shared.Logging;

public static class SerilogSetup
{
    private const int RetainedFileCount = 30;

    public static void Configure(string appName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(appName);
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("App", appName)
            .WriteTo.Console()
            .WriteTo.File($"logs/{appName.ToLowerInvariant()}-.log", rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: RetainedFileCount, shared: true)
            .CreateLogger();
    }
}
