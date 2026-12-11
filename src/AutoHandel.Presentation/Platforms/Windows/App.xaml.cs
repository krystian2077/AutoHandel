using AutoHandel.Presentation.Helpers;

namespace AutoHandel.Presentation.WinUI;

/// <summary>WinUI entry point of the MAUI app.</summary>
public partial class App : MauiWinUIApplication
{
    public App()
    {
        InitializeComponent();
        UnhandledException += OnUnhandledException;
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    // An exception on the UI thread would close the app. Mark it handled and show a Polish message instead.
    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        var errorHandler = Services.GetService<IErrorHandler>();
        if (errorHandler is null)
        {
            return;
        }

        e.Handled = true;
        _ = errorHandler.HandleAsync(e.Exception);
    }
}
