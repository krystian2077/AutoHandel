using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.CompanySettings;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Company settings list: key-value pairs such as company data, numbering, rates and margins.</summary>
public sealed class CompanySettingsViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<CompanySettingListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<CompanySettingListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<CompanySettingListItem>, PagedResult<CompanySettingListItem>>(new(criteria), ct);

    private static TableDescriptor<CompanySettingListItem> CreateTable() => new TableDescriptor<CompanySettingListItem>()
        .Column(s => s.SettingKey, AppResources.CompanySettingsColumnKey, weight: 2)
        .Column(s => s.SettingValue, AppResources.CompanySettingsColumnValue, weight: 2)
        .Column(s => s.Description, AppResources.CompanySettingsColumnDescription, weight: 3);
}
