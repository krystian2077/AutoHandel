using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AutoHandel.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Owns the IsActive column (ADR-009). Turns DELETE into UPDATE IsActive = 0, because accounting documents
/// and their history must not disappear; the global query filter then hides the row. Tables without IsActive
/// (AuditLog) are deleted normally. Also marks new rows as active (see MarkNewRowsActive).
/// Registered first, so the timestamp and audit interceptors already see the final values.
/// </summary>
public sealed class SoftDeleteInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        MarkNewRowsActive(eventData.Context);
        ConvertDeletes(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        MarkNewRowsActive(eventData.Context);
        ConvertDeletes(eventData.Context);
        return ValueTask.FromResult(result);
    }

    // The database default for IsActive is 1, but EF Core 10 treats "true" as the "not set" value of such a
    // bool, so a new entity (IsActive = false by C# default) would be inserted as inactive and stay invisible.
    private static void MarkNewRowsActive(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var added = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added && e.Metadata.FindProperty(EntityColumns.IsActive) is not null);

        foreach (var entry in added)
        {
            entry.Property(EntityColumns.IsActive).CurrentValue = true;
        }
    }

    private static void ConvertDeletes(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var deleted = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Deleted && e.Metadata.FindProperty(EntityColumns.IsActive) is not null);

        foreach (var entry in deleted.ToList())
        {
            // Unchanged first, then change one property: EF updates only IsActive, not every column.
            entry.State = EntityState.Unchanged;
            entry.Property(EntityColumns.IsActive).CurrentValue = false;
        }
    }
}
