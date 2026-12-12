using System.ComponentModel;

namespace AutoHandel.Presentation.ViewModels.Base;

/// <summary>State of one filter on the screen: the chosen option. A change reloads the list (callback).</summary>
public sealed class ListFilter : INotifyPropertyChanged
{
    private readonly Action _changed;
    private FilterOption _selectedOption;

    public ListFilter(FilterDescriptor descriptor, Action changed)
    {
        Descriptor = descriptor;
        _changed = changed;
        _selectedOption = descriptor.Options[0];
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public FilterDescriptor Descriptor { get; }

    public IReadOnlyList<FilterOption> Options => Descriptor.Options;

    public FilterOption SelectedOption
    {
        get => _selectedOption;
        set
        {
            if (value is null || value == _selectedOption)
            {
                return;
            }

            SetSelected(value);
            _changed();
        }
    }

    /// <summary>Back to the first option without reloading (the caller reloads once after clearing everything).</summary>
    public void Reset() => SetSelected(Descriptor.Options[0]);

    private void SetSelected(FilterOption option)
    {
        _selectedOption = option;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedOption)));
    }
}
