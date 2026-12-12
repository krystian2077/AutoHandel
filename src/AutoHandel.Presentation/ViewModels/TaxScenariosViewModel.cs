using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.TaxScenarios;
using AutoHandel.Domain.Common;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Tax scenario list (Z1–Z9 purchase, S1–S5 sale) with the taxes each scenario triggers.</summary>
public sealed class TaxScenariosViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<TaxScenarioListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<TaxScenarioListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<TaxScenarioListItem>, PagedResult<TaxScenarioListItem>>(new(criteria), ct);

    private static TableDescriptor<TaxScenarioListItem> CreateTable() => new TableDescriptor<TaxScenarioListItem>()
        .Column(t => t.Code, AppResources.TaxScenariosColumnCode, weight: 0.6)
        .Column(t => t.Name, AppResources.ColumnName, weight: 4)
        .Column(t => t.Kind, AppResources.TaxScenariosColumnKind, display: DisplayText.Enum)
        .Column(t => t.HasCustomsDuty, AppResources.TaxScenariosColumnDuty, display: DisplayText.YesNo)
        .Column(t => t.HasExcise, AppResources.TaxScenariosColumnExcise, display: DisplayText.YesNo)
        .Column(t => t.HasPcc, AppResources.TaxScenariosColumnPcc, display: DisplayText.YesNo)
        .Column(t => t.HasImportVat, AppResources.TaxScenariosColumnImportVat, display: DisplayText.YesNo)
        .Column(t => t.VatRate, AppResources.TaxScenariosColumnVatRate, format: "{0:0.##} %")
        .Column(t => t.IsMarginScheme, AppResources.TaxScenariosColumnMargin, display: DisplayText.YesNo)
        .Filter(ListFilterKeys.Kind, AppResources.TaxScenariosColumnKind, DisplayText.EnumOptions<TaxScenarioKind>());
}
