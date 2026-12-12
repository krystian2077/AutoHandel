using AutoHandel.Application.Common.Lists;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.ViewModels.Base;
using AwesomeAssertions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace AutoHandel.Presentation.Tests.ViewModels;

public sealed class CollectionViewModelTests
{
    private readonly IListQuery<string> _source = Substitute.For<IListQuery<string>>();
    private readonly IErrorHandler _errorHandler = Substitute.For<IErrorHandler>();

    public CollectionViewModelTests() =>
        _source.GetPageAsync(Arg.Any<ListCriteria>(), Arg.Any<CancellationToken>())
            .Returns(call => Page(call.Arg<ListCriteria>().Page, totalCount: 45, "a", "b"));

    [Fact]
    public async Task LoadCommand_FirstLoad_ShowsRowsAndPaging()
    {
        var viewModel = CreateViewModel();

        await viewModel.LoadCommand.ExecuteAsync();

        viewModel.Items.Should().Equal("a", "b");
        viewModel.TotalCount.Should().Be(45);
        viewModel.TotalPages.Should().Be(3);
        viewModel.NextPageCommand.CanExecute(null).Should().BeTrue();
        viewModel.PreviousPageCommand.CanExecute(null).Should().BeFalse();
    }

    [Fact]
    public async Task NextPageCommand_AfterFirstPage_AsksForSecondPage()
    {
        var viewModel = CreateViewModel();
        await viewModel.LoadCommand.ExecuteAsync();

        viewModel.NextPageCommand.Execute(null);
        await viewModel.LoadTask;

        viewModel.Page.Should().Be(2);
        await _source.Received(1).GetPageAsync(Arg.Is<ListCriteria>(c => c.Page == 2), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchText_TypedTwiceWithinDelay_SendsOnlyLastSearch()
    {
        var viewModel = CreateViewModel();

        viewModel.SearchText = "To";
        viewModel.SearchText = "Toyota";
        await viewModel.LoadTask;

        await _source.DidNotReceive().GetPageAsync(Arg.Is<ListCriteria>(c => c.Search == "To"), Arg.Any<CancellationToken>());
        await _source.Received(1).GetPageAsync(Arg.Is<ListCriteria>(c => c.Search == "Toyota"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoadCommand_OlderSlowAnswerArrivesLast_ShowsNewerAnswer()
    {
        var slowAnswer = new TaskCompletionSource<PagedResult<string>>();
        _source.GetPageAsync(Arg.Is<ListCriteria>(c => c.Search == null), Arg.Any<CancellationToken>()).Returns(slowAnswer.Task);
        _source.GetPageAsync(Arg.Is<ListCriteria>(c => c.Search == "new"), Arg.Any<CancellationToken>()).Returns(Page(1, 1, "new"));
        var viewModel = CreateViewModel();

        var olderLoad = viewModel.LoadCommand.ExecuteAsync();
        viewModel.SearchText = "new";
        await viewModel.LoadTask;
        slowAnswer.SetResult(Page(1, 1, "old"));
        await olderLoad;

        viewModel.Items.Should().Equal("new");
    }

    [Fact]
    public async Task SortCommand_ClickedTwice_SortsDescendingAndShowsArrow()
    {
        var viewModel = CreateViewModel();
        var header = viewModel.Headers[0];

        header.SortCommand.Execute(null);
        header.SortCommand.Execute(null);
        await viewModel.LoadTask;

        header.Text.Should().Be("Długość ▼");
        await _source.Received(1).GetPageAsync(
            Arg.Is<ListCriteria>(c => c.SortBy == nameof(string.Length) && c.Descending), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SelectedFilterOption_Changed_ReloadsFirstPageWithFilter()
    {
        var viewModel = CreateViewModel();
        await viewModel.LoadCommand.ExecuteAsync();
        viewModel.NextPageCommand.Execute(null);
        await viewModel.LoadTask;

        viewModel.Filters[0].SelectedOption = viewModel.Filters[0].Options[1];
        await viewModel.LoadTask;

        await _source.Received(1).GetPageAsync(
            Arg.Is<ListCriteria>(c => c.Page == 1 && c.Filters!["Kind"] == "short"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ClearCommand_AfterSearchAndFilter_ResetsAll()
    {
        var viewModel = CreateViewModel();
        viewModel.SearchText = "x";
        viewModel.Filters[0].SelectedOption = viewModel.Filters[0].Options[1];
        await viewModel.LoadTask;

        viewModel.ClearCommand.Execute(null);
        await viewModel.LoadTask;

        viewModel.SearchText.Should().BeEmpty();
        viewModel.Filters[0].SelectedOption.Value.Should().BeNull();
        await _source.Received().GetPageAsync(
            Arg.Is<ListCriteria>(c => c.Search == null && c.Filters!.Count == 0), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoadCommand_SourceFails_ShowsErrorAndReportsIt()
    {
        var failure = new InvalidOperationException("database is down");
        _source.GetPageAsync(Arg.Any<ListCriteria>(), Arg.Any<CancellationToken>()).ThrowsAsync(failure);
        var viewModel = CreateViewModel();

        await viewModel.LoadCommand.ExecuteAsync();

        viewModel.HasError.Should().BeTrue();
        viewModel.IsLoading.Should().BeFalse();
        await _errorHandler.Received(1).HandleAsync(failure);
    }

    [Fact]
    public async Task LoadCommand_RowsFound_StateIsData()
    {
        var viewModel = CreateViewModel();

        await viewModel.LoadCommand.ExecuteAsync();

        viewModel.State.Should().Be(ListState.Data);
    }

    [Fact]
    public async Task LoadCommand_NoRowsWithoutCriteria_StateIsEmpty()
    {
        _source.GetPageAsync(Arg.Any<ListCriteria>(), Arg.Any<CancellationToken>()).Returns(Page(1, 0));
        var viewModel = CreateViewModel();

        await viewModel.LoadCommand.ExecuteAsync();

        viewModel.State.Should().Be(ListState.Empty);
        viewModel.IsEmpty.Should().BeTrue();
    }

    [Fact]
    public async Task SearchText_NoRowsFound_StateIsNoResults()
    {
        _source.GetPageAsync(Arg.Any<ListCriteria>(), Arg.Any<CancellationToken>()).Returns(Page(1, 0));
        var viewModel = CreateViewModel();

        viewModel.SearchText = "zzz";
        await viewModel.LoadTask;

        viewModel.State.Should().Be(ListState.NoResults);
        viewModel.HasNoResults.Should().BeTrue();
    }

    [Fact]
    public async Task LoadCommand_FailsAfterRowsWereShown_ClearsRowsAndShowsError()
    {
        var viewModel = CreateViewModel();
        await viewModel.LoadCommand.ExecuteAsync();
        _source.GetPageAsync(Arg.Any<ListCriteria>(), Arg.Any<CancellationToken>()).ThrowsAsync(new TimeoutException());

        await viewModel.LoadCommand.ExecuteAsync();

        viewModel.Items.Should().BeEmpty("old rows would look like an answer to the new query");
        viewModel.State.Should().Be(ListState.Error);
    }

    [Fact]
    public void NewViewModel_BeforeFirstLoad_StateIsLoading()
    {
        var viewModel = CreateViewModel();

        viewModel.IsFirstLoad.Should().BeTrue();
    }

    private TestListViewModel CreateViewModel() => new(_source, _errorHandler);

    private static PagedResult<string> Page(int page, int totalCount, params string[] items) =>
        new(items, totalCount, page, PageSize: 20);

    // The smallest concrete list: rows are strings, the page comes from the substitute.
    private sealed class TestListViewModel(IListQuery<string> source, IErrorHandler errorHandler)
        : CollectionViewModel<string>(
            new TableDescriptor<string>()
                .Column(s => s.Length, "Długość")
                .Filter("Kind", "Rodzaj", [new(null, "Wszystkie"), new("short", "Krótkie")]),
            errorHandler)
    {
        protected override Task<PagedResult<string>> LoadPageAsync(ListCriteria criteria, CancellationToken ct) =>
            source.GetPageAsync(criteria, ct);
    }
}
