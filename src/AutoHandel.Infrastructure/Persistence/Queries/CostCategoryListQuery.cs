using System.Linq.Expressions;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.CostCategories;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>Cost category list, by default in the order set by the user (SortOrder), with a "tax or not" filter.</summary>
public sealed class CostCategoryListQuery(AutoHandelDbContext db) : ListQueryBase<CostCategory, CostCategoryListItem>(db)
{
    protected override Expression<Func<CostCategory, CostCategoryListItem>> Projection => c => new CostCategoryListItem
    {
        CostCategoryId = c.CostCategoryId,
        Name = c.Name,
        IsTax = c.IsTax,
        IncludedInMargin = c.IncludedInMargin,
        SortOrder = c.SortOrder,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<CostCategoryListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<CostCategoryListItem, object?>>>
        {
            [nameof(CostCategoryListItem.SortOrder)] = c => c.SortOrder,
            [nameof(CostCategoryListItem.Name)] = c => c.Name,
            [nameof(CostCategoryListItem.IsTax)] = c => c.IsTax,
            [nameof(CostCategoryListItem.IncludedInMargin)] = c => c.IncludedInMargin,
        };

    protected override string DefaultSort => nameof(CostCategoryListItem.SortOrder);

    protected override IQueryable<CostCategoryListItem> ApplySearch(IQueryable<CostCategoryListItem> items, string search) =>
        items.Where(c => c.Name.Contains(search));

    // "true" / "false" from the screen; anything else means no filter.
    protected override IQueryable<CostCategoryListItem> ApplyFilters(
        IQueryable<CostCategoryListItem> items, IReadOnlyDictionary<string, string> filters) =>
        filters.TryGetValue(ListFilterKeys.IsTax, out var text) && bool.TryParse(text, out var isTax)
            ? items.Where(c => c.IsTax == isTax)
            : items;
}
