namespace AutoHandel.Domain.Common;

/// <summary>
/// Outcome of an operation that returns no value: success, or failure with at least one business error.
/// Business rules return a failure instead of throwing (ADR-006); exceptions stay for technical failures.
/// </summary>
public class Result : IResultFactory<Result>
{
    protected Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        if (isSuccess == errors.Count > 0)
        {
            throw new ArgumentException("A success has no errors and a failure has at least one.", nameof(errors));
        }

        IsSuccess = isSuccess;
        Errors = errors;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public IReadOnlyList<Error> Errors { get; }

    public static Result Success() => new(true, []);

    public static Result Failure(Error error) => new(false, [error]);

    public static Result Failure(IReadOnlyList<Error> errors) => new(false, errors);

    /// <summary>Lets a method declared as returning Result simply write: return VehicleErrors.NotFound;</summary>
    public static implicit operator Result(Error error) => Failure(error);
}
