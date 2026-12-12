namespace AutoHandel.Application.Common.Lists;

/// <summary>
/// Port for reading one page of a list. Application says what it needs (criteria in, page out);
/// Infrastructure builds the LINQ query, so Application does not depend on EF Core.
/// </summary>
public interface IListQuery<TItem>
{
    Task<PagedResult<TItem>> GetPageAsync(ListCriteria criteria, CancellationToken ct);
}
