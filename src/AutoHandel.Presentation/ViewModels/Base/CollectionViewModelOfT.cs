using System.Collections;
using System.Collections.ObjectModel;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Presentation.Helpers;

namespace AutoHandel.Presentation.ViewModels.Base;

/// <summary>
/// Template Method: the base class decides when and how a page is loaded; a concrete list only says
/// where the page comes from (LoadPageAsync), usually one call to the dispatcher.
/// </summary>
public abstract class CollectionViewModel<TItem>(TableDescriptor<TItem> table, IErrorHandler errorHandler)
    : CollectionViewModel(table, errorHandler)
{
    /// <summary>ObservableCollection tells the CollectionView about every change, so the screen refreshes itself.</summary>
    public ObservableCollection<TItem> Items { get; } = [];

    public override IEnumerable Rows => Items;

    /// <summary>The one step a concrete list fills in: get the page for these criteria.</summary>
    protected abstract Task<PagedResult<TItem>> LoadPageAsync(ListCriteria criteria, CancellationToken ct);

    private protected sealed override void ClearRows() => Items.Clear();

    private protected sealed override async Task<(int TotalCount, int TotalPages)> LoadAndShowAsync(
        ListCriteria criteria, CancellationToken ct)
    {
        var page = await LoadPageAsync(criteria, ct);
        ct.ThrowIfCancellationRequested();

        Items.Clear();
        foreach (var item in page.Items)
        {
            Items.Add(item);
        }

        return (page.TotalCount, page.TotalPages);
    }
}
