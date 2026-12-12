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
        var errorLabel = new Label { Text = AppResources.ListError, Style = Resource<Style>("SecondaryText") };
        errorLabel.SetBinding(IsVisibleProperty, static (CollectionViewModel vm) => vm.HasError);

        var grid = new Grid
        {
            RowDefinitions = [new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)],
            RowSpacing = Resource<double>("SpacingS"),
        };
        grid.Add(new FilterBar(), 0, 0);
        grid.Add(errorLabel, 0, 1);
        grid.Add(BuildHeader(viewModel), 0, 2);
        grid.Add(BuildRows(viewModel.Table), 0, 3);
        grid.Add(new PagerBar(), 0, 4);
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

    private static CollectionView BuildRows(TableDescriptor table)
    {
        var rows = new CollectionView
        {
            SelectionMode = SelectionMode.Single,
            ItemTemplate = new DataTemplate(() => BuildRow(table)),
            EmptyView = new Label
            {
                Text = AppResources.ListEmpty,
                Style = Resource<Style>("SecondaryText"),
                Margin = Resource<Thickness>("CardPadding"),
            },
        };
        rows.SetBinding(ItemsView.ItemsSourceProperty, static (CollectionViewModel vm) => vm.Rows);
        return rows;
    }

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
