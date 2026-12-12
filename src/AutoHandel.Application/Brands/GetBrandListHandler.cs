using AutoHandel.Application.Abstractions;
using AutoHandel.Application.Common.Messaging;

namespace AutoHandel.Application.Brands;

/// <summary>
/// Use case "show the brand list". For now it only passes the call to the port; filters, sorting and
/// paging (step 1.2) and permissions (F8) are added here and in the decorators, not in the view model.
/// </summary>
public sealed class GetBrandListHandler(IBrandListQuery brands)
    : IQueryHandler<GetBrandListQuery, IReadOnlyList<BrandListItem>>
{
    public Task<IReadOnlyList<BrandListItem>> HandleAsync(GetBrandListQuery query, CancellationToken ct) =>
        brands.GetAsync(ct);
}
