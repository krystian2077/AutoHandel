using Microsoft.Extensions.Logging;

namespace AutoHandel.Application.Common.Decorators;

/// <summary>
/// Log messages of LoggingDecorator. [LoggerMessage] makes the compiler generate the logging code,
/// so a disabled log level costs nothing and numbers are not boxed.
/// </summary>
internal static partial class CommandLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "{Command} succeeded in {ElapsedMs} ms")]
    public static partial void Succeeded(ILogger logger, string command, long elapsedMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Command} failed in {ElapsedMs} ms: {ErrorCodes}")]
    public static partial void Failed(ILogger logger, string command, long elapsedMs, string errorCodes);

    [LoggerMessage(Level = LogLevel.Error, Message = "{Command} threw after {ElapsedMs} ms")]
    public static partial void Threw(ILogger logger, Exception exception, string command, long elapsedMs);
}
