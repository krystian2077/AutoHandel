using System.Linq.Expressions;
using AutoHandel.Application.Brands;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>
/// Brand list. Archived brands are skipped by the soft delete filter; ModelCount is a subquery in the same
/// SELECT (counts only active models), so there is no extra query per row (no N+1).
/// </summary>
public sealed class BrandListQuery(AutoHandelDbContext db) : ListQueryBase<Brand, BrandListItem>(db)
{
    protected override Expression<Func<Brand, BrandListItem>> Projection => b => new BrandListItem
    {
        BrandId = b.BrandId,
        Name = b.Name,
        CountryOfOrigin = b.CountryOfOrigin,
        ModelCount = b.VehicleModels.Count,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<BrandListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<BrandListItem, object?>>>
        {
            [nameof(BrandListItem.Name)] = b => b.Name,
            [nameof(BrandListItem.CountryOfOrigin)] = b => b.CountryOfOrigin,
            [nameof(BrandListItem.ModelCount)] = b => b.ModelCount,
        };

    protected override string DefaultSort => nameof(BrandListItem.Name);

    // Contains becomes LIKE '%text%' with the wildcards in the text escaped; the collation ignores case.
    protected override IQueryable<BrandListItem> ApplySearch(IQueryable<BrandListItem> items, string search) =>
        items.Where(b => b.Name.Contains(search) || (b.CountryOfOrigin != null && b.CountryOfOrigin.Contains(search)));
}
