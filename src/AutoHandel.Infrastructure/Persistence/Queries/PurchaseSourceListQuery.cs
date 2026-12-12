using System.Linq.Expressions;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.PurchaseSources;
using AutoHandel.Domain.Common;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>Purchase source list with search by name and website and a filter by source type.</summary>
public sealed class PurchaseSourceListQuery(AutoHandelDbContext db) : ListQueryBase<PurchaseSource, PurchaseSourceListItem>(db)
{
    protected override Expression<Func<PurchaseSource, PurchaseSourceListItem>> Projection => p => new PurchaseSourceListItem
    {
        PurchaseSourceId = p.PurchaseSourceId,
        Name = p.Name,
        Type = (PurchaseSourceType)p.Type,
        CommissionPercent = p.CommissionPercent,
        Website = p.Website,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<PurchaseSourceListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<PurchaseSourceListItem, object?>>>
        {
            [nameof(PurchaseSourceListItem.Name)] = p => p.Name,
            [nameof(PurchaseSourceListItem.Type)] = p => p.Type,
            [nameof(PurchaseSourceListItem.CommissionPercent)] = p => p.CommissionPercent,
            [nameof(PurchaseSourceListItem.Website)] = p => p.Website,
        };

    protected override string DefaultSort => nameof(PurchaseSourceListItem.Name);

    protected override IQueryable<PurchaseSourceListItem> ApplySearch(IQueryable<PurchaseSourceListItem> items, string search) =>
        items.Where(p => p.Name.Contains(search) || (p.Website != null && p.Website.Contains(search)));

    protected override IQueryable<PurchaseSourceListItem> ApplyFilters(
        IQueryable<PurchaseSourceListItem> items, IReadOnlyDictionary<string, string> filters) =>
        TryGetEnumFilter<PurchaseSourceType>(filters, ListFilterKeys.Type, out var type) ? items.Where(p => p.Type == type) : items;
}
