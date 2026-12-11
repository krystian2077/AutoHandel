using System.Windows.Input;

namespace AutoHandel.Presentation.Helpers;

/// <summary>
/// Command for asynchronous actions (database, NBP, PDF). While the action runs the command is disabled,
/// so a double click does not start it twice. Exceptions go to <paramref name="onError"/>.
/// </summary>
public sealed class AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null, Func<Exception, Task>? onError = null)
    : ICommand
{
    private bool _isRunning;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_isRunning && (canExecute?.Invoke() ?? true);

    // ICommand.Execute returns void, so this is the one place where async void is acceptable:
    // it is the entry point of a UI event. With onError, exceptions are handled in ExecuteAsync;
    // without it they reach the global error handler (App) instead of being silently lost.
    public async void Execute(object? parameter) => await ExecuteAsync();

    /// <summary>Runs the action; can be awaited (e.g. in unit tests).</summary>
    public async Task ExecuteAsync()
    {
        if (!CanExecute(null))
        {
            return;
        }

        SetRunning(true);
        try
        {
            await execute();
        }
        catch (Exception ex) when (onError is not null)
        {
            await onError(ex);
        }
        finally
        {
            SetRunning(false);
        }
    }

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    private void SetRunning(bool isRunning)
    {
        _isRunning = isRunning;
        RaiseCanExecuteChanged();
    }
}
