using AutoHandel.Application;
using AutoHandel.Presentation.Dialogs;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Navigation;
using AutoHandel.Presentation.ViewModels;
using AutoHandel.Presentation.Views;
using Microsoft.Extensions.Logging;

namespace AutoHandel.Presentation;

/// <summary>
/// Composition Root: the only place that knows all concrete classes and wires them together (DI).
/// Infrastructure registrations (DbContext, integrations) come here in step 0.6 via AddInfrastructure().
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddApplication();
        AddServices(builder.Services);
        AddViews(builder.Services);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    // Singletons: one instance for the whole app (stateless services, the theme, the shell).
    private static void AddServices(IServiceCollection services)
    {
        services.AddSingleton(Preferences.Default);
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<INavigationService, ShellNavigationService>();
        services.AddSingleton<IErrorHandler, ErrorHandler>();
    }

    // Transient pages and view models: a fresh instance each time a page is opened.
    private static void AddViews(IServiceCollection services)
    {
        services.AddTransient<PlaceholderPage>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<SettingsViewModel>();
    }
}
