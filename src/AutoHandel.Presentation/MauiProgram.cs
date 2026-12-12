using AutoHandel.Application;
using AutoHandel.Infrastructure;
using AutoHandel.Infrastructure.Logging;
using AutoHandel.Presentation.Dialogs;
using AutoHandel.Presentation.Helpers;
using AutoHandel.Presentation.Navigation;
using AutoHandel.Presentation.ViewModels;
using AutoHandel.Presentation.Views;
using Microsoft.Extensions.Logging;

namespace AutoHandel.Presentation;

/// <summary>
/// Composition Root: the only place that knows all concrete classes and wires them together (DI).
/// This is the only file in Presentation that may reference Infrastructure (dependency rule, ADR-001).
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(Environment.GetEnvironmentVariable("AUTOHANDEL_DB"));
        builder.Logging.AddFileLogging();
        AddServices(builder.Services);
        AddViews(builder.Services);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();
        var logger = app.Services.GetRequiredService<ILogger<App>>();
        StartupLog.Started(logger, AppInfo.Current.VersionString);
        return app;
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
        services.AddTransient<BrandsPage>();
        services.AddTransient<BrandsViewModel>();
        services.AddTransient<CountriesPage>();
        services.AddTransient<CountriesViewModel>();
        services.AddTransient<BranchesPage>();
        services.AddTransient<BranchesViewModel>();
        services.AddTransient<CustomersPage>();
        services.AddTransient<CustomersViewModel>();
        services.AddTransient<PurchaseSourcesPage>();
        services.AddTransient<PurchaseSourcesViewModel>();
        services.AddTransient<ServiceProvidersPage>();
        services.AddTransient<ServiceProvidersViewModel>();
        services.AddTransient<CostCategoriesPage>();
        services.AddTransient<CostCategoriesViewModel>();
        services.AddTransient<TaxScenariosPage>();
        services.AddTransient<TaxScenariosViewModel>();
        services.AddTransient<CompanySettingsPage>();
        services.AddTransient<CompanySettingsViewModel>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<SettingsViewModel>();
    }
}
