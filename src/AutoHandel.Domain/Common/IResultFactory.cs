namespace AutoHandel.Domain.Common;

/// <summary>
/// Lets generic code (the validation decorator) create a failed Result or Result&lt;T&gt;
/// without knowing which of the two it is: TResult.Failure(errors).
/// </summary>
public interface IResultFactory<TSelf>
    where TSelf : IResultFactory<TSelf>
{
    static abstract TSelf Failure(IReadOnlyList<Error> errors);
}
