using AutoHandel.Application.Abstractions;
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

        // Read-side ports (list queries): scoped, because they use the scoped DbContext.
        services.AddScoped<IBrandListQuery, BrandListQuery>();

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
