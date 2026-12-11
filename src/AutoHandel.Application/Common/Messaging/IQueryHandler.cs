namespace AutoHandel.Application.Common.Messaging;

/// <summary>
/// A use case that only reads (vehicle list, dashboard). It changes nothing, so it needs no validation
/// or transaction and returns plain read models (list items, PagedResult).
/// </summary>
public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken ct);
}
