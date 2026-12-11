using AutoHandel.Application.Common.Messaging;
using AutoHandel.Domain.Common;

namespace AutoHandel.Application.Common.Decorators;

/// <summary>
/// Place for the permission check: does the current user have the permission assigned to this command?
/// For now it lets everything through, because user accounts and roles come in phase F8.
/// It is already in the pipeline so that adding the check later changes one class, not the handlers.
/// </summary>
public sealed class AuthorizationDecorator<TCommand, TResult>(ICommandHandler<TCommand, TResult> inner)
    : ICommandHandler<TCommand, TResult>
    where TResult : Result
{
    // TODO(krystian): F8 – inject ICurrentUser and return a failure when the permission is missing.
    public Task<TResult> HandleAsync(TCommand command, CancellationToken ct) => inner.HandleAsync(command, ct);
}
