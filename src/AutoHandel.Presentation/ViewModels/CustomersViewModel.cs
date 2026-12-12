using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.Customers;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Customer list. PESEL is only masked here (ADR-018); the list never decrypts it.</summary>
public sealed class CustomersViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<CustomerListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<CustomerListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<CustomerListItem>, PagedResult<CustomerListItem>>(new(criteria), ct);

    private static TableDescriptor<CustomerListItem> CreateTable() => new TableDescriptor<CustomerListItem>()
        .Column(c => c.DisplayName, AppResources.CustomersColumnName, weight: 3)
        .Column(c => c.IsCompany, AppResources.CustomersColumnKind, display: v => v is true ? AppResources.CustomerKindCompany : AppResources.CustomerKindPerson)
        .Column(c => c.Nip, AppResources.ColumnNip, display: DisplayText.Nip)
        .Column(c => c.HasPesel, AppResources.CustomersColumnPesel, display: DisplayText.Pesel)
        .Column(c => c.City, AppResources.ColumnCity)
        .Column(c => c.Phone, AppResources.ColumnPhone)
        .Column(c => c.Email, AppResources.ColumnEmail, weight: 2)
        .Column(c => c.GdprConsent, AppResources.CustomersColumnGdpr, display: DisplayText.YesNo)
        .Filter(ListFilterKeys.Kind, AppResources.CustomersColumnKind,
        [
            new(null, AppResources.ListFilterAll),
            new(CustomerListFilters.Person, AppResources.CustomerKindPerson),
            new(CustomerListFilters.Company, AppResources.CustomerKindCompany),
        ]);
}
