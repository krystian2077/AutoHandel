using System.Linq.Expressions;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.TaxScenarios;
using AutoHandel.Domain.Common;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>Tax scenario list (Z1–Z9, S1–S5) sorted by code, with a filter purchase / sale.</summary>
public sealed class TaxScenarioListQuery(AutoHandelDbContext db) : ListQueryBase<TaxScenario, TaxScenarioListItem>(db)
{
    protected override Expression<Func<TaxScenario, TaxScenarioListItem>> Projection => t => new TaxScenarioListItem
    {
        TaxScenarioId = t.TaxScenarioId,
        Code = t.Code,
        Name = t.Name,
        Kind = (TaxScenarioKind)t.Kind,
        HasCustomsDuty = t.HasCustomsDuty,
        HasExcise = t.HasExcise,
        HasPcc = t.HasPcc,
        HasImportVat = t.HasImportVat,
        VatRate = t.VatRate,
        IsMarginScheme = t.IsMarginScheme,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<TaxScenarioListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<TaxScenarioListItem, object?>>>
        {
            [nameof(TaxScenarioListItem.Code)] = t => t.Code,
            [nameof(TaxScenarioListItem.Name)] = t => t.Name,
            [nameof(TaxScenarioListItem.Kind)] = t => t.Kind,
            [nameof(TaxScenarioListItem.VatRate)] = t => t.VatRate,
        };

    protected override string DefaultSort => nameof(TaxScenarioListItem.Code);

    protected override IQueryable<TaxScenarioListItem> ApplySearch(IQueryable<TaxScenarioListItem> items, string search) =>
        items.Where(t => t.Code.Contains(search) || t.Name.Contains(search));

    protected override IQueryable<TaxScenarioListItem> ApplyFilters(
        IQueryable<TaxScenarioListItem> items, IReadOnlyDictionary<string, string> filters) =>
        TryGetEnumFilter<TaxScenarioKind>(filters, ListFilterKeys.Kind, out var kind) ? items.Where(t => t.Kind == kind) : items;
}
