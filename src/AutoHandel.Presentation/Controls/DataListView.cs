using AutoHandel.Presentation.Resources.Strings;
using AutoHandel.Presentation.ViewModels.Base;

namespace AutoHandel.Presentation.Controls;

/// <summary>
/// The shared list control: filter bar, sortable column headers, rows and pager, built from the
/// TableDescriptor of the page's CollectionViewModel. Written in C# because the columns are known only at
/// run time (they come from the description); it is view code, the list logic stays in the view model.
/// Usage: &lt;controls:DataListView /&gt; on a page whose BindingContext is a CollectionViewModel.
/// </summary>
public sealed class DataListView : ContentView
{
    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        Content = BindingContext is CollectionViewModel viewModel ? Build(viewModel) : null;
    }

    private static Grid Build(CollectionViewModel viewModel)
    {
        var grid = new Grid
        {
            RowDefinitions = [new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)],
            RowSpacing = Resource<double>("SpacingS"),
        };
        grid.Add(new FilterBar(), 0, 0);
        grid.Add(BuildHeader(viewModel), 0, 1);
        grid.Add(BuildRows(viewModel), 0, 2);
        grid.Add(new PagerBar(), 0, 3);
        return grid;
    }

    // One flat button per column: a click sorts by it, the arrow shows the current order.
    private static Grid BuildHeader(CollectionViewModel viewModel)
    {
        var header = NewColumnsGrid(viewModel.Table);
        for (var i = 0; i < viewModel.Headers.Count; i++)
        {
            var button = new Button { BindingContext = viewModel.Headers[i], Style = Resource<Style>("ColumnHeaderButton") };
            button.SetBinding(Button.TextProperty, static (ColumnHeader h) => h.Text);
            button.SetBinding(Button.CommandProperty, static (ColumnHeader h) => h.SortCommand);
            header.Add(button, i, 0);
        }

        return header;
    }

    private static CollectionView BuildRows(CollectionViewModel viewModel)
    {
        var rows = new CollectionView
        {
            SelectionMode = SelectionMode.Single,
            ItemTemplate = new DataTemplate(() => BuildRow(viewModel.Table)),
            EmptyView = BuildStates(viewModel),
        };
        rows.SetBinding(ItemsView.ItemsSourceProperty, static (CollectionViewModel vm) => vm.Rows);
        return rows;
    }

    // Shown instead of rows when there are none: one message per screen state (documentation chapter 21).
    private static VerticalStackLayout BuildStates(CollectionViewModel viewModel)
    {
        var loading = new HorizontalStackLayout { Spacing = Resource<double>("SpacingS") };
        loading.Add(new ActivityIndicator { IsRunning = true });
        loading.Add(Message(AppResources.ListLoading));
        loading.SetBinding(IsVisibleProperty, static (CollectionViewModel vm) => vm.IsFirstLoad);

        var empty = Message(AppResources.ListEmpty);
        empty.SetBinding(IsVisibleProperty, static (CollectionViewModel vm) => vm.IsEmpty);

        var noResults = MessageWithAction(AppResources.ListNoResults, AppResources.ListClearFilters, viewModel.ClearCommand);
        noResults.SetBinding(IsVisibleProperty, static (CollectionViewModel vm) => vm.HasNoResults);

        var error = MessageWithAction(AppResources.ListError, AppResources.ListRetry, viewModel.LoadCommand);
        error.SetBinding(IsVisibleProperty, static (CollectionViewModel vm) => vm.HasError);

        return new VerticalStackLayout
        {
            BindingContext = viewModel,
            Padding = Resource<Thickness>("CardPadding"),
            Children = { loading, empty, noResults, error },
        };
    }

    private static Label Message(string text) =>
        new() { Text = text, Style = Resource<Style>("SecondaryText"), VerticalOptions = LayoutOptions.Center };

    private static VerticalStackLayout MessageWithAction(string text, string action, System.Windows.Input.ICommand command) =>
        new()
        {
            Spacing = Resource<double>("SpacingS"),
            Children = { Message(text), new Button { Text = action, Command = command, HorizontalOptions = LayoutOptions.Start } },
        };

    // Bound by property name from the description: the row type is known only at run time.
    private static Grid BuildRow(TableDescriptor table)
    {
        var row = NewColumnsGrid(table);
        for (var i = 0; i < table.Columns.Count; i++)
        {
            var column = table.Columns[i];
            var converter = column.Display is null ? null : new DisplayConverter(column.Display);
            var cell = new Label { VerticalOptions = LayoutOptions.Center };
            cell.SetBinding(Label.TextProperty, new Binding(column.Key, converter: converter, stringFormat: column.Format));
            row.Add(cell, i, 0);
        }

        return row;
    }

    private static Grid NewColumnsGrid(TableDescriptor table)
    {
        var grid = new Grid { Padding = Resource<Thickness>("TableCellPadding"), ColumnSpacing = Resource<double>("SpacingM") };
        foreach (var column in table.Columns)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(column.Weight, GridUnitType.Star)));
        }

        return grid;
    }

    // Design tokens from Styles.xaml/Colors.xaml, the same ones the XAML pages use.
    private static T Resource<T>(string key) => (T)Microsoft.Maui.Controls.Application.Current!.Resources[key];
}
