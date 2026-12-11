using AutoHandel.Domain.Common;

namespace AutoHandel.Application.Common.Messaging;

/// <summary>
/// A use case that changes state (buy a vehicle, add a cost). One class per use case.
/// It always returns a Result, so a broken business rule is a value, not an exception (ADR-006).
/// </summary>
public interface ICommandHandler<in TCommand, TResult>
    where TResult : Result
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken ct);
}
