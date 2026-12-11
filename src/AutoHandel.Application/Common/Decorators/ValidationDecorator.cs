using AutoHandel.Application.Common.Messaging;
using AutoHandel.Domain.Common;
using FluentValidation;

namespace AutoHandel.Application.Common.Decorators;

/// <summary>
/// Runs all FluentValidation validators for the command before the handler. If any rule fails, it returns
/// a failed result with one Error per field and the handler is not called at all.
/// </summary>
public sealed class ValidationDecorator<TCommand, TResult>(
    ICommandHandler<TCommand, TResult> inner,
    IEnumerable<IValidator<TCommand>> validators)
    : ICommandHandler<TCommand, TResult>
    where TResult : Result, IResultFactory<TResult>
{
    public async Task<TResult> HandleAsync(TCommand command, CancellationToken ct)
    {
        var errors = await ValidateAsync(command, ct);
        if (errors.Count > 0)
        {
            return TResult.Failure(errors);
        }

        return await inner.HandleAsync(command, ct);
    }

    private async Task<List<Error>> ValidateAsync(TCommand command, CancellationToken ct)
    {
        var errors = new List<Error>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(command, ct);
            errors.AddRange(result.Errors.Select(f => new Error(f.ErrorCode, f.ErrorMessage, f.PropertyName)));
        }

        return errors;
    }
}
