using System.ComponentModel;
using System.Runtime.CompilerServices;
using AutoHandel.Presentation.Helpers;

namespace AutoHandel.Presentation.ViewModels.Base;

/// <summary>
/// Base class of every view model (lecture: ViewModelBase). Implements INotifyPropertyChanged, so a binding
/// in XAML refreshes the control when a property changes, and runs actions safely (busy flag + error handling).
/// </summary>
public abstract class ViewModelBase(IErrorHandler errorHandler) : INotifyPropertyChanged
{
    private bool _isBusy;

    /// <summary>Shared error handling, also for derived classes that run their own async work (lists).</summary>
    protected IErrorHandler ErrorHandler { get; } = errorHandler;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>True while a long action runs; views show a spinner and disable buttons.</summary>
    public bool IsBusy
    {
        get => _isBusy;
        private set => SetProperty(ref _isBusy, value);
    }

    /// <summary>
    /// Sets the backing field and notifies the view. [CallerMemberName] fills in the property name,
    /// so a setter writes just SetProperty(ref _field, value). Returns false when nothing changed.
    /// </summary>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// Runs an action with IsBusy set; an exception is logged and shown as a Polish message instead of
    /// crashing the app. A second call while the first is still running is ignored.
    /// </summary>
    protected async Task ExecuteSafeAsync(Func<Task> action)
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            await ErrorHandler.HandleAsync(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
