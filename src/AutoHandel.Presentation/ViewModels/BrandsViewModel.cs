using System.Collections.ObjectModel;
using AutoHandel.Application.Brands;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.ViewModels.Base;
// MAUI has its own IDispatcher (the UI thread) in its global usings; this one sends queries to use cases.
using IDispatcher = AutoHandel.Application.Common.Messaging.IDispatcher;

namespace AutoHandel.Presentation.ViewModels;

/// <summary>
/// Brand list (lecture: FakturyViewModel). The view model knows only IDispatcher: it sends a query and
/// shows the rows; it does not know the handler, EF Core or SQL. The page runs LoadCommand when it appears.
/// </summary>
public sealed class BrandsViewModel : ViewModelBase
{
    private readonly IDispatcher _dispatcher;

    public BrandsViewModel(IDispatcher dispatcher, IErrorHandler errorHandler)
        : base(errorHandler)
    {
        _dispatcher = dispatcher;
        LoadCommand = new AsyncRelayCommand(() => ExecuteSafeAsync(LoadAsync));
    }

    /// <summary>
    /// ObservableCollection, not List: it tells the CollectionView about every Add and Clear,
    /// so the screen updates without rebinding.
    /// </summary>
    public ObservableCollection<BrandListItem> Brands { get; } = [];

    public AsyncRelayCommand LoadCommand { get; }

    private async Task LoadAsync()
    {
        // No cancellation yet: the list has no filters that could start a newer query (step 1.2 adds them).
        var brands = await _dispatcher.QueryAsync<GetBrandListQuery, IReadOnlyList<BrandListItem>>(
            new GetBrandListQuery(), CancellationToken.None);

        Brands.Clear();
        foreach (var brand in brands)
        {
            Brands.Add(brand);
        }
    }
}
