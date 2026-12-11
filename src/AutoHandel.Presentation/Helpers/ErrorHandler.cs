using AutoHandel.Presentation.Dialogs;
using AutoHandel.Presentation.Resources.Strings;
using Microsoft.Extensions.Logging;

namespace AutoHandel.Presentation.Helpers;

/// <summary>
/// Used by ViewModelBase.ExecuteSafeAsync and by the global handlers in App.
/// The user sees a short Polish message; the details (stack trace) go only to the log.
/// </summary>
public sealed class ErrorHandler(IDialogService dialogs, ILogger<ErrorHandler> logger) : IErrorHandler
{
    public async Task HandleAsync(Exception exception)
    {
        logger.LogError(exception, "Unexpected error");
        await dialogs.ShowAlertAsync(AppResources.ErrorTitle, AppResources.ErrorUnexpected, AppResources.Ok);
    }
}
