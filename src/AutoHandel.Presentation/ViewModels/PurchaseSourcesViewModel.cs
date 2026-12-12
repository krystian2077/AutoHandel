using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.PurchaseSources;
using AutoHandel.Domain.Common;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Purchase source list: portals, auctions, dealers and private sellers.</summary>
public sealed class PurchaseSourcesViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<PurchaseSourceListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<PurchaseSourceListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<PurchaseSourceListItem>, PagedResult<PurchaseSourceListItem>>(new(criteria), ct);

    private static TableDescriptor<PurchaseSourceListItem> CreateTable() => new TableDescriptor<PurchaseSourceListItem>()
        .Column(p => p.Name, AppResources.ColumnName, weight: 2)
        .Column(p => p.Type, AppResources.ColumnType, display: DisplayText.Enum)
        .Column(p => p.CommissionPercent, AppResources.PurchaseSourcesColumnCommission, format: "{0:0.##} %")
        .Column(p => p.Website, AppResources.PurchaseSourcesColumnWebsite, weight: 2)
        .Filter(ListFilterKeys.Type, AppResources.ColumnType, DisplayText.EnumOptions<PurchaseSourceType>());
}
