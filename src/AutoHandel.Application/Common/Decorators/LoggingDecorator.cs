using System.Diagnostics;
using AutoHandel.Application.Common.Messaging;
using AutoHandel.Domain.Common;
using Microsoft.Extensions.Logging;

namespace AutoHandel.Application.Common.Decorators;

/// <summary>
/// Logs the command name, duration and outcome. It logs only the type name and error codes,
/// never the command data, because commands can carry personal data (no personal data in logs).
/// </summary>
public sealed class LoggingDecorator<TCommand, TResult>(
    ICommandHandler<TCommand, TResult> inner,
    ILogger<LoggingDecorator<TCommand, TResult>> logger)
    : ICommandHandler<TCommand, TResult>
    where TResult : Result
{
    public async Task<TResult> HandleAsync(TCommand command, CancellationToken ct)
    {
        var name = typeof(TCommand).Name;
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await inner.HandleAsync(command, ct);
            LogOutcome(name, result, stopwatch.ElapsedMilliseconds);
            return result;
        }
        catch (Exception ex)
        {
            CommandLog.Threw(logger, ex, name, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    private void LogOutcome(string name, TResult result, long elapsedMs)
    {
        if (result.IsSuccess)
        {
            CommandLog.Succeeded(logger, name, elapsedMs);
            return;
        }

        // Building the list of codes costs a little, so skip it when warnings are not logged.
        if (!logger.IsEnabled(LogLevel.Warning))
        {
            return;
        }

        var codes = string.Join(", ", result.Errors.Select(e => e.Code));
        CommandLog.Failed(logger, name, elapsedMs, codes);
    }
}
