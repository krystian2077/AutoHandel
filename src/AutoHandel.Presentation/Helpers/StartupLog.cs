using Microsoft.Extensions.Logging;

namespace AutoHandel.Presentation.Helpers;

/// <summary>
/// First line of every log file: when the app started and which version. Helps to match a bug report
/// to a release. [LoggerMessage] generates the logging code at compile time.
/// </summary>
internal static partial class StartupLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "AutoHandel {Version} started")]
    public static partial void Started(ILogger logger, string version);
}
