namespace AutoHandel.Presentation.Dialogs;

/// <summary>
/// Message boxes for view models. A view model never calls Page.DisplayAlertAsync directly,
/// so it does not need a page and can be tested with a fake dialog service.
/// </summary>
public interface IDialogService
{
    Task ShowAlertAsync(string title, string message, string cancel);

    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);
}
