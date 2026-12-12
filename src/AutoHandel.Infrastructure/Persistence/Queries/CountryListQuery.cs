using System.Linq.Expressions;
using AutoHandel.Application.Countries;
using AutoHandel.Domain.Common;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>Country list with search by name, ISO code and currency, and a filter by customs zone.</summary>
public sealed class CountryListQuery(AutoHandelDbContext db) : ListQueryBase<Country, CountryListItem>(db)
{
    protected override Expression<Func<Country, CountryListItem>> Projection => c => new CountryListItem
    {
        CountryId = c.CountryId,
        Name = c.Name,
        IsoCode = c.IsoCode,
        Zone = (CountryZone)c.Zone,
        CurrencyCode = c.CurrencyCode,
        DefaultDutyRate = c.DefaultDutyRate,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<CountryListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<CountryListItem, object?>>>
        {
            [nameof(CountryListItem.Name)] = c => c.Name,
            [nameof(CountryListItem.IsoCode)] = c => c.IsoCode,
            [nameof(CountryListItem.Zone)] = c => c.Zone,
            [nameof(CountryListItem.CurrencyCode)] = c => c.CurrencyCode,
            [nameof(CountryListItem.DefaultDutyRate)] = c => c.DefaultDutyRate,
        };

    protected override string DefaultSort => nameof(CountryListItem.Name);

    protected override IQueryable<CountryListItem> ApplySearch(IQueryable<CountryListItem> items, string search) =>
        items.Where(c => c.Name.Contains(search) || c.IsoCode.Contains(search) || c.CurrencyCode.Contains(search));

    protected override IQueryable<CountryListItem> ApplyFilters(
        IQueryable<CountryListItem> items, IReadOnlyDictionary<string, string> filters) =>
        TryGetEnumFilter<CountryZone>(filters, CountryListFilters.Zone, out var zone) ? items.Where(c => c.Zone == zone) : items;
}
