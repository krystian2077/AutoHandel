namespace AutoHandel.Presentation.Dialogs;

public sealed class DialogService : IDialogService
{
    public Task ShowAlertAsync(string title, string message, string cancel) =>
        MainThread.InvokeOnMainThreadAsync(() => CurrentPage()?.DisplayAlertAsync(title, message, cancel) ?? Task.CompletedTask);

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel) =>
        MainThread.InvokeOnMainThreadAsync(() => CurrentPage()?.DisplayAlertAsync(title, message, accept, cancel) ?? Task.FromResult(false));

    // The app has one window; before it exists there is nothing to show a dialog on.
    private static Page? CurrentPage() =>
        Microsoft.Maui.Controls.Application.Current is { Windows.Count: > 0 } app ? app.Windows[0].Page : null;
}
