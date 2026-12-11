using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Resources.Strings;

namespace AutoHandel.Presentation;

// Full name: inside AutoHandel.* the bare word "Application" means our AutoHandel.Application namespace.
public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly IErrorHandler _errorHandler;

    public App(IThemeService themeService, IErrorHandler errorHandler)
    {
        InitializeComponent();
        _errorHandler = errorHandler;
        themeService.ApplySavedTheme();
        RegisterGlobalErrorHandlers();
    }

    // The shell is created here, after InitializeComponent has loaded Colors.xaml and Styles.xaml:
    // AppShell.xaml uses {StaticResource ...}, which fails if the shell is built before App's resources exist.
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new AppShell())
        {
            Title = AppResources.AppTitle,
            MinimumWidth = 1280,  // documentation chapter 21: minimum window 1280 x 720
            MinimumHeight = 720,
        };

    // Last line of defence for errors not caught by ExecuteSafeAsync. The Windows UI thread handler
    // is in Platforms/Windows/App.xaml.cs; here are the .NET ones (background threads, forgotten tasks).
    private void RegisterGlobalErrorHandlers()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            _ = _errorHandler.HandleAsync((Exception)e.ExceptionObject);

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            e.SetObserved();
            _ = _errorHandler.HandleAsync(e.Exception);
        };
    }
}
