using AutoHandel.Application.Common.Messaging;

namespace AutoHandel.Application.Common.Lists;

/// <summary>
/// One generic handler for every list: it passes the criteria to the list's port. A list therefore needs no
/// handler of its own, only a projection in Infrastructure and a registration with AddList&lt;TItem&gt;().
/// </summary>
public sealed class GetListHandler<TItem>(IListQuery<TItem> listQuery)
    : IQueryHandler<GetListQuery<TItem>, PagedResult<TItem>>
{
    public Task<PagedResult<TItem>> HandleAsync(GetListQuery<TItem> query, CancellationToken ct) =>
        listQuery.GetPageAsync(query.Criteria, ct);
}
