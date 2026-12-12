using System.Globalization;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;

namespace AutoHandel.Infrastructure.Logging;

/// <summary>
/// Serilog behind the standard ILogger: one file per day in %LocalAppData%\AutoHandel\logi, last 30 days kept.
/// Microsoft and EF Core logs only from Warning up, so SQL commands (which may carry customer data)
/// never reach the file. No personal data in logs.
/// </summary>
public static class FileLogging
{
    private const int DaysToKeep = 30;

    public static string LogFolder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoHandel", "logi");

    public static ILoggingBuilder AddFileLogging(this ILoggingBuilder logging)
    {
        var logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .WriteTo.File(
                Path.Combine(LogFolder, "autohandel-.log"),
                rollingInterval: RollingInterval.Day,
                formatProvider: CultureInfo.InvariantCulture,
                retainedFileCountLimit: DaysToKeep)
            .CreateLogger();

        return logging.AddSerilog(logger, dispose: true);
    }
}
