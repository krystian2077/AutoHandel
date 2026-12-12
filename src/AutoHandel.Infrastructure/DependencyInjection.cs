using AutoHandel.Application.Abstractions;
using AutoHandel.Application.Branches;
using AutoHandel.Application.Brands;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.CompanySettings;
using AutoHandel.Application.CostCategories;
using AutoHandel.Application.Countries;
using AutoHandel.Application.Customers;
using AutoHandel.Application.PurchaseSources;
using AutoHandel.Application.ServiceProviders;
using AutoHandel.Application.TaxScenarios;
using AutoHandel.Infrastructure.Persistence;
using AutoHandel.Infrastructure.Persistence.Interceptors;
using AutoHandel.Infrastructure.Persistence.Queries;
using AutoHandel.Infrastructure.Security;
using AutoHandel.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AutoHandel.Infrastructure;

/// <summary>Registers the Infrastructure layer. Called once from MauiProgram (the composition root).</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<ICurrentUser, LocalCurrentUser>();

        // Scoped like the DbContext: the dispatcher opens one scope per use case (ADR-013),
        // so every use case gets a fresh context with its own interceptors.
        services.AddScoped<SoftDeleteInterceptor>();
        services.AddScoped<TimestampInterceptor>();
        services.AddScoped<AuditInterceptor>();
        services.AddDbContext<AutoHandelDbContext>(
            (provider, options) => ConfigureDbContext(provider, options, connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Read side: one IListQuery per list (projection + search + sort white list), scoped like the DbContext.
        services.AddScoped<IListQuery<BrandListItem>, BrandListQuery>();
        services.AddScoped<IListQuery<CountryListItem>, CountryListQuery>();
        services.AddScoped<IListQuery<BranchListItem>, BranchListQuery>();
        services.AddScoped<IListQuery<CustomerListItem>, CustomerListQuery>();
        services.AddScoped<IListQuery<PurchaseSourceListItem>, PurchaseSourceListQuery>();
        services.AddScoped<IListQuery<ServiceProviderListItem>, ServiceProviderListQuery>();
        services.AddScoped<IListQuery<CostCategoryListItem>, CostCategoryListQuery>();
        services.AddScoped<IListQuery<TaxScenarioListItem>, TaxScenarioListQuery>();
        services.AddScoped<IListQuery<CompanySettingListItem>, CompanySettingListQuery>();

        return services;
    }

    private static void ConfigureDbContext(
        IServiceProvider provider, DbContextOptionsBuilder options, string? connectionString)
    {
        options.UseSqlServer(RequireConnectionString(connectionString));

        // Order matters: soft delete first, so timestamps and audit see the delete as an update.
        options.AddInterceptors(
            provider.GetRequiredService<SoftDeleteInterceptor>(),
            provider.GetRequiredService<TimestampInterceptor>(),
            provider.GetRequiredService<AuditInterceptor>());
    }

    // Checked when the first DbContext is created, not at startup: the window and menu still open
    // without a database, and the error handler shows the message on the first database use.
    private static string RequireConnectionString(string? connectionString) =>
        string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException(
                "No connection string. Set the user environment variable AUTOHANDEL_DB (see README).")
            : connectionString;
}
