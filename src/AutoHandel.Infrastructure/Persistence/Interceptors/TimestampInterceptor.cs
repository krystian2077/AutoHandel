using AutoHandel.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AutoHandel.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Sets CreatedAt on insert and UpdatedAt on update, from IClock (UTC), so no handler has to remember it
/// and tests can use a fixed time.
/// </summary>
public sealed class TimestampInterceptor(IClock clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        SetTimestamps(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        SetTimestamps(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void SetTimestamps(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = clock.UtcNow;
        foreach (var entry in context.ChangeTracker.Entries())
        {
            var column = entry.State switch
            {
                EntityState.Added => EntityColumns.CreatedAt,
                EntityState.Modified => EntityColumns.UpdatedAt,
                _ => null,
            };

            if (column is not null && entry.Metadata.FindProperty(column) is not null)
            {
                entry.Property(column).CurrentValue = now;
            }
        }
    }
}
