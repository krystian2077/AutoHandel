using AutoHandel.Domain.Common;

namespace AutoHandel.Application.Common.Messaging;

/// <summary>
/// The single entry point from view models to use cases (own CQRS-lite instead of MediatR, ADR-005).
/// A view model knows only this interface, never the handlers or the database.
/// </summary>
public interface IDispatcher
{
    Task<TResult> SendAsync<TCommand, TResult>(TCommand command, CancellationToken ct)
        where TResult : Result, IResultFactory<TResult>;

    Task<TResult> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken ct);
}
