using AutoHandel.Application.Common.Decorators;
using AutoHandel.Domain.Common;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AutoHandel.Application.Common.Messaging;

/// <summary>
/// Creates a new DI scope for every call, so each use case gets its own short-lived DbContext (ADR-013),
/// and wraps command handlers in decorators: Logging → Authorization → Validation → Handler.
/// </summary>
public sealed class Dispatcher(IServiceScopeFactory scopeFactory) : IDispatcher
{
    public async Task<TResult> SendAsync<TCommand, TResult>(TCommand command, CancellationToken ct)
        where TResult : Result, IResultFactory<TResult>
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var pipeline = BuildCommandPipeline<TCommand, TResult>(scope.ServiceProvider);
        return await pipeline.HandleAsync(command, ct);
    }

    public async Task<TResult> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<IQueryHandler<TQuery, TResult>>();
        return await handler.HandleAsync(query, ct);
    }

    // Built from the inside out: the handler is wrapped by validation, then authorization, then logging,
    // so logging runs first and sees the outcome of everything inside it.
    private static LoggingDecorator<TCommand, TResult> BuildCommandPipeline<TCommand, TResult>(IServiceProvider services)
        where TResult : Result, IResultFactory<TResult>
    {
        var handler = services.GetRequiredService<ICommandHandler<TCommand, TResult>>();
        var validation = new ValidationDecorator<TCommand, TResult>(handler, services.GetServices<IValidator<TCommand>>());
        var authorization = new AuthorizationDecorator<TCommand, TResult>(validation);
        var logger = services.GetRequiredService<ILogger<LoggingDecorator<TCommand, TResult>>>();
        return new LoggingDecorator<TCommand, TResult>(authorization, logger);
    }
}
