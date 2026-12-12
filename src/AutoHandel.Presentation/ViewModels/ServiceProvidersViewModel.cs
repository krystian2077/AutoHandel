using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.ServiceProviders;
using AutoHandel.Domain.Common;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Service provider list: workshops, transport, customs agencies and others.</summary>
public sealed class ServiceProvidersViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<ServiceProviderListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<ServiceProviderListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<ServiceProviderListItem>, PagedResult<ServiceProviderListItem>>(new(criteria), ct);

    private static TableDescriptor<ServiceProviderListItem> CreateTable() => new TableDescriptor<ServiceProviderListItem>()
        .Column(s => s.Name, AppResources.ColumnName, weight: 2)
        .Column(s => s.Specialization, AppResources.ServiceProvidersColumnSpecialization, display: DisplayText.Enum)
        .Column(s => s.City, AppResources.ColumnCity)
        .Column(s => s.Phone, AppResources.ColumnPhone)
        .Column(s => s.Nip, AppResources.ColumnNip, display: DisplayText.Nip)
        .Column(s => s.Rating, AppResources.ServiceProvidersColumnRating, format: "{0} / 5")
        .Filter(ListFilterKeys.Specialization, AppResources.ServiceProvidersColumnSpecialization,
            DisplayText.EnumOptions<ServiceProviderSpecialization>());
}
