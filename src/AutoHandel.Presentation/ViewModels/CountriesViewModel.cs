using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.Countries;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Country list with a filter by customs zone (EU, EFTA/EEA, outside the EU).</summary>
public sealed class CountriesViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<CountryListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<CountryListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<CountryListItem>, PagedResult<CountryListItem>>(new(criteria), ct);

    private static TableDescriptor<CountryListItem> CreateTable() => new TableDescriptor<CountryListItem>()
        .Column(c => c.Name, AppResources.CountriesColumnName, weight: 2)
        .Column(c => c.IsoCode, AppResources.CountriesColumnIsoCode)
        .Column(c => c.Zone, AppResources.CountriesColumnZone, display: value => ZoneName(value as byte?))
        .Column(c => c.CurrencyCode, AppResources.CountriesColumnCurrency)
        .Column(c => c.DefaultDutyRate, AppResources.CountriesColumnDutyRate, format: "{0:0.##} %")
        .Filter(CountryListFilters.Zone, AppResources.CountriesColumnZone,
        [
            new(null, AppResources.ListFilterAll),
            new("1", AppResources.ZoneEu),
            new("2", AppResources.ZoneEfta),
            new("3", AppResources.ZoneOutsideEu),
        ]);

    // Zone numbers as in CK_Country_Zone: 1 EU, 2 EFTA/EEA, 3 outside the EU.
    private static string? ZoneName(byte? zone) => zone switch
    {
        1 => AppResources.ZoneEu,
        2 => AppResources.ZoneEfta,
        3 => AppResources.ZoneOutsideEu,
        _ => null,
    };
}
