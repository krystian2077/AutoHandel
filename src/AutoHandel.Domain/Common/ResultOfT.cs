using System.Diagnostics.CodeAnalysis;

namespace AutoHandel.Domain.Common;

/// <summary>
/// Outcome of an operation that returns a value on success (for example the id of a new purchase).
/// Reading Value of a failure is a programming error, so it throws.
/// </summary>
[SuppressMessage("Design", "CA1000:Do not declare static members on generic types",
    Justification = "Factory methods are the point of a Result type; Failure is required by IResultFactory.")]
public sealed class Result<T> : Result, IResultFactory<Result<T>>
{
    private readonly T? _value;

    private Result(T value)
        : base(true, [])
    {
        _value = value;
    }

    private Result(IReadOnlyList<Error> errors)
        : base(false, errors)
    {
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot read the value of a failed result.");

    public static Result<T> Success(T value) => new(value);

    public static new Result<T> Failure(Error error) => new([error]);

    public static new Result<T> Failure(IReadOnlyList<Error> errors) => new(errors);

    /// <summary>Lets a handler write: return purchase.PurchaseId;</summary>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>Lets a handler write: return VehicleErrors.NotFound;</summary>
    public static implicit operator Result<T>(Error error) => Failure(error);
}
