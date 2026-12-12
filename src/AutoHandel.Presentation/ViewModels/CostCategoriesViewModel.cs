using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.CostCategories;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Cost category list, in the order the user set (SortOrder).</summary>
public sealed class CostCategoriesViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<CostCategoryListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<CostCategoryListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<CostCategoryListItem>, PagedResult<CostCategoryListItem>>(new(criteria), ct);

    private static TableDescriptor<CostCategoryListItem> CreateTable() => new TableDescriptor<CostCategoryListItem>()
        .Column(c => c.SortOrder, AppResources.CostCategoriesColumnOrder)
        .Column(c => c.Name, AppResources.ColumnName, weight: 3)
        .Column(c => c.IsTax, AppResources.CostCategoriesColumnIsTax, display: DisplayText.YesNo)
        .Column(c => c.IncludedInMargin, AppResources.CostCategoriesColumnInMargin, display: DisplayText.YesNo)
        .Filter(ListFilterKeys.IsTax, AppResources.CostCategoriesColumnIsTax, DisplayText.YesNoOptions());
}
