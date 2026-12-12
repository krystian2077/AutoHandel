using System.Collections;
using System.Diagnostics.CodeAnalysis;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Presentation.Helpers;

namespace AutoHandel.Presentation.ViewModels.Base;

/// <summary>
/// Everything a list screen does, written once (lecture: KolekcjaViewModel): search with a 300 ms delay,
/// filters, sorting by column, paging, loading and error state. Not generic, so the shared list view can bind
/// to it with x:DataType; the typed rows live in CollectionViewModel&lt;TItem&gt;.
/// </summary>
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "A CancellationTokenSource without a timeout holds nothing to release; replaced ones are disposed "
        + "in StartLoad. IDisposable on a transient view model would make the root DI container keep every instance.")]
public abstract class CollectionViewModel : ViewModelBase
{
    /// <summary>Wait this long after the last key press, so typing "Toyota" sends one query, not six.</summary>
    public static readonly TimeSpan SearchDelay = TimeSpan.FromMilliseconds(300);

    private CancellationTokenSource? _loadCancellation;
    private string _searchText = string.Empty;
    private string? _sortBy;
    private bool _descending;
    private int _page = 1;
    private int _totalCount;
    private int _totalPages;
    private bool _isLoading;
    private ListState _state = ListState.Loading;

    protected CollectionViewModel(TableDescriptor table, IErrorHandler errorHandler)
        : base(errorHandler)
    {
        ArgumentNullException.ThrowIfNull(table);
        Table = table;
        Headers = [.. table.Columns.Select(c => new ColumnHeader(c, SortBy))];
        Filters = [.. table.Filters.Select(f => new ListFilter(f, () => StartLoad(TimeSpan.Zero, resetPage: true)))];
        LoadCommand = new AsyncRelayCommand(() => StartLoad(TimeSpan.Zero, resetPage: false));
        NextPageCommand = new RelayCommand(() => GoToPage(_page + 1), () => _page < _totalPages);
        PreviousPageCommand = new RelayCommand(() => GoToPage(_page - 1), () => _page > 1);
        ClearCommand = new RelayCommand(Clear);
    }

    public TableDescriptor Table { get; }

    public IReadOnlyList<ColumnHeader> Headers { get; }

    public IReadOnlyList<ListFilter> Filters { get; }

    /// <summary>The rows for the CollectionView (typed in CollectionViewModel&lt;TItem&gt;).</summary>
    public abstract IEnumerable Rows { get; }

    public AsyncRelayCommand LoadCommand { get; }

    public RelayCommand NextPageCommand { get; }

    public RelayCommand PreviousPageCommand { get; }

    public RelayCommand ClearCommand { get; }

    /// <summary>The load started last; tests and callers can await it.</summary>
    public Task LoadTask { get; private set; } = Task.CompletedTask;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value ?? string.Empty))
            {
                StartLoad(SearchDelay, resetPage: true);
            }
        }
    }

    public int Page
    {
        get => _page;
        private set => SetProperty(ref _page, value);
    }

    public int TotalCount
    {
        get => _totalCount;
        private set => SetProperty(ref _totalCount, value);
    }

    public int TotalPages
    {
        get => _totalPages;
        private set => SetProperty(ref _totalPages, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set => SetProperty(ref _isLoading, value);
    }

    /// <summary>Which of the five screen states the list is in; the view shows the matching message.</summary>
    public ListState State
    {
        get => _state;
        private set
        {
            if (SetProperty(ref _state, value))
            {
                OnPropertyChanged(nameof(IsFirstLoad));
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(HasNoResults));
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    // One bool per message, because a XAML binding can show or hide a control only by a bool.
    public bool IsFirstLoad => State == ListState.Loading;

    public bool IsEmpty => State == ListState.Empty;

    public bool HasNoResults => State == ListState.NoResults;

    public bool HasError => State == ListState.Error;

    /// <summary>True when a search text or a filter narrows the list (an empty result is then "no results").</summary>
    public bool IsFiltered =>
        !string.IsNullOrWhiteSpace(_searchText) || Filters.Any(f => f.SelectedOption.Value is not null);

    /// <summary>Loads one page and shows it; returns the total count and the number of pages.</summary>
    private protected abstract Task<(int TotalCount, int TotalPages)> LoadAndShowAsync(
        ListCriteria criteria, CancellationToken ct);

    /// <summary>Removes the rows on the screen (after a failed load).</summary>
    private protected abstract void ClearRows();

    /// <summary>
    /// Starts a new load and cancels the one still running, so an older, slower answer can never overwrite
    /// the newer one. A delay (search) is cancelled the same way: each key press restarts the 300 ms.
    /// </summary>
    private Task StartLoad(TimeSpan delay, bool resetPage)
    {
        if (resetPage)
        {
            Page = 1;
        }

        _loadCancellation?.Cancel();
        _loadCancellation?.Dispose();
        _loadCancellation = new CancellationTokenSource();
        LoadTask = LoadAsync(delay, _loadCancellation.Token);
        return LoadTask;
    }

    private async Task LoadAsync(TimeSpan delay, CancellationToken ct)
    {
        try
        {
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, ct);
            }

            IsLoading = true;
            var (totalCount, totalPages) = await LoadAndShowAsync(CreateCriteria(), ct);
            TotalCount = totalCount;
            TotalPages = totalPages;
            State = totalCount > 0 ? ListState.Data : IsFiltered ? ListState.NoResults : ListState.Empty;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // A newer load replaced this one: nothing to show, nothing to report.
        }
        catch (Exception ex)
        {
            // Old rows would look like a valid answer to the new criteria, so the screen shows only the error.
            ClearRows();
            State = ListState.Error;
            await ErrorHandler.HandleAsync(ex);
        }
        finally
        {
            // Only the newest load ends the loading state; a cancelled one leaves it to its successor.
            if (!ct.IsCancellationRequested)
            {
                IsLoading = false;
                NextPageCommand.RaiseCanExecuteChanged();
                PreviousPageCommand.RaiseCanExecuteChanged();
            }
        }
    }

    private ListCriteria CreateCriteria() => new(
        Search: string.IsNullOrWhiteSpace(_searchText) ? null : _searchText,
        SortBy: _sortBy,
        Descending: _descending,
        Page: _page,
        PageSize: Table.PageSize,
        Filters: Filters
            .Where(f => f.SelectedOption.Value is not null)
            .ToDictionary(f => f.Descriptor.Key, f => f.SelectedOption.Value!));

    // First click sorts ascending, a second click on the same column turns the order around.
    private void SortBy(string key)
    {
        _descending = _sortBy == key && !_descending;
        _sortBy = key;
        ShowSortInHeaders();
        StartLoad(TimeSpan.Zero, resetPage: true);
    }

    private void GoToPage(int page)
    {
        Page = page;
        StartLoad(TimeSpan.Zero, resetPage: false);
    }

    // Everything back to the start, then one load (not one per cleared field).
    private void Clear()
    {
        _searchText = string.Empty;
        OnPropertyChanged(nameof(SearchText));
        foreach (var filter in Filters)
        {
            filter.Reset();
        }

        _sortBy = null;
        _descending = false;
        ShowSortInHeaders();
        StartLoad(TimeSpan.Zero, resetPage: true);
    }

    private void ShowSortInHeaders()
    {
        foreach (var header in Headers)
        {
            header.ShowSort(_sortBy, _descending);
        }
    }
}
