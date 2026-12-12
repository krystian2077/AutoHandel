using AutoHandel.Application.Brands;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>
/// Brand list (lecture: FakturyViewModel). The base class does search, sorting and paging; this class only
/// describes the columns and says where a page comes from.
/// </summary>
public sealed class BrandsViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<BrandListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<BrandListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<BrandListItem>, PagedResult<BrandListItem>>(new(criteria), ct);

    private static TableDescriptor<BrandListItem> CreateTable() => new TableDescriptor<BrandListItem>()
        .Column(b => b.Name, AppResources.BrandsColumnName, weight: 2)
        .Column(b => b.CountryOfOrigin, AppResources.BrandsColumnCountry, weight: 2)
        .Column(b => b.ModelCount, AppResources.BrandsColumnModels);
}
