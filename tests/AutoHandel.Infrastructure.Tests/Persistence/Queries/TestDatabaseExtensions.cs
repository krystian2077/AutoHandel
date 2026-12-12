using AutoHandel.Application.Abstractions;
using AutoHandel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

/// <summary>Shared steps of the list query tests: a plain context for reading, the real infrastructure for writing.</summary>
public static class TestDatabaseExtensions
{
    /// <summary>A context like one dispatcher scope gets; interceptors (e.g. a command counter) are optional.</summary>
    public static AutoHandelDbContext CreateContext(this TestDatabase database, params IInterceptor[] interceptors)
    {
        ArgumentNullException.ThrowIfNull(database);
        var options = new DbContextOptionsBuilder<AutoHandelDbContext>()
            .UseSqlServer(database.ConnectionString)
            .AddInterceptors(interceptors)
            .Options;
        return new AutoHandelDbContext(options);
    }

    /// <summary>
    /// Saves test rows through AddInfrastructure, so the interceptors work as in the app: new rows are active,
    /// timestamps are set and Remove becomes an archive (IsActive = 0).
    /// </summary>
    public static async Task SaveAsync(this TestDatabase database, Action<AutoHandelDbContext> change)
    {
        ArgumentNullException.ThrowIfNull(database);
        ArgumentNullException.ThrowIfNull(change);
        await using var services = new ServiceCollection()
            .AddLogging()
            .AddInfrastructure(database.ConnectionString)
            .BuildServiceProvider();
        await using var scope = services.CreateAsyncScope();
        change(scope.ServiceProvider.GetRequiredService<AutoHandelDbContext>());
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }

    /// <summary>Short unique prefix for names, so tests sharing one database never see each other's rows.</summary>
    public static string UniquePrefix() => $"T{Guid.NewGuid():N}"[..9];
}
