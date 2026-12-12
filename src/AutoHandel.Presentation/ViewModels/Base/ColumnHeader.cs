using System.ComponentModel;
using AutoHandel.Presentation.Helpers;

namespace AutoHandel.Presentation.ViewModels.Base;

/// <summary>
/// State of one column header: its text with the sort arrow and the command that sorts by this column.
/// Kept in the view model, so the arrow logic is tested without a window.
/// </summary>
public sealed class ColumnHeader : INotifyPropertyChanged
{
    private string _text;

    public ColumnHeader(ColumnDescriptor column, Action<string> sortBy)
    {
        Column = column;
        _text = column.Header;
        SortCommand = new RelayCommand(() => sortBy(column.Key));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ColumnDescriptor Column { get; }

    public RelayCommand SortCommand { get; }

    public string Text
    {
        get => _text;
        private set
        {
            _text = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
        }
    }

    /// <summary>▲ ascending, ▼ descending, nothing when the list is sorted by another column.</summary>
    public void ShowSort(string? sortBy, bool descending) =>
        Text = sortBy != Column.Key ? Column.Header : Column.Header + (descending ? " ▼" : " ▲");
}
