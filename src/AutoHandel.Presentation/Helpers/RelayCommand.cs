using System.Windows.Input;

namespace AutoHandel.Presentation.Helpers;

/// <summary>
/// Synchronous command for MVVM: a button binds its Command to it, the view model supplies the action.
/// Hand-written on purpose (course syllabus) instead of CommunityToolkit.Mvvm.
/// </summary>
public sealed class RelayCommand(Action execute, Func<bool>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    // The button asks this before it is enabled; no predicate means "always enabled".
    public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;

    public void Execute(object? parameter)
    {
        if (CanExecute(parameter))
        {
            execute();
        }
    }

    // Call when the state behind canExecute changes, so bound buttons re-check CanExecute.
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
