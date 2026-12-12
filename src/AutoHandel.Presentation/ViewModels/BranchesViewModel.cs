using AutoHandel.Application.Branches;

using AutoHandel.Application.Common.Lists;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>Branch list: company locations with their own document numbering.</summary>
public sealed class BranchesViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
    : CollectionViewModel<BranchListItem>(CreateTable(), errorHandler)
{
    protected override Task<PagedResult<BranchListItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
        dispatcher.QueryAsync<GetListQuery<BranchListItem>, PagedResult<BranchListItem>>(new(criteria), ct);

    private static TableDescriptor<BranchListItem> CreateTable() => new TableDescriptor<BranchListItem>()
        .Column(b => b.Name, AppResources.ColumnName, weight: 2)
        .Column(b => b.City, AppResources.ColumnCity)
        .Column(b => b.Street, AppResources.ColumnStreet, weight: 2)
        .Column(b => b.Nip, AppResources.ColumnNip, display: DisplayText.Nip)
        .Column(b => b.NumberingPrefix, AppResources.BranchesColumnPrefix);
}
