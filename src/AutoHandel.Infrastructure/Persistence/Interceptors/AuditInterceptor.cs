using AutoHandel.Application.Abstractions;
using AutoHandel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AutoHandel.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Writes an AuditLog row for every inserted, updated and (soft-)deleted row: who, when, table, key,
/// operation and values before/after as JSON (ADR-009). Handlers contain no audit code.
/// Updates and deletes are logged before the save. Inserts are logged right after it, because a new row
/// gets its IDENTITY id only from the database; UnitOfWork keeps both steps in one transaction.
/// Stateful (remembers pending inserts), so it is registered per DI scope, like the DbContext.
/// </summary>
public sealed class AuditInterceptor(ICurrentUser currentUser, IClock clock) : SaveChangesInterceptor
{
    private readonly List<EntityEntry> _pendingInserts = [];
    private Guid _correlationId;
    private bool _isSavingInsertAudit;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
        throw new NotSupportedException("Use SaveChangesAsync: every database call in AutoHandel is asynchronous.");

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context && !_isSavingInsertAudit)
        {
            AuditChangesBeforeSave(context);
        }

        return ValueTask.FromResult(result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context && !_isSavingInsertAudit && _pendingInserts.Count > 0)
        {
            await SaveInsertAuditAsync(context, cancellationToken);
        }

        return result;
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        _pendingInserts.Clear();
        return Task.CompletedTask;
    }

    private void AuditChangesBeforeSave(DbContext context)
    {
        _correlationId = Guid.NewGuid();
        var changed = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not AuditLog && e.State is EntityState.Added or EntityState.Modified)
            .ToList();

        foreach (var entry in changed)
        {
            if (entry.State == EntityState.Added)
            {
                _pendingInserts.Add(entry);
            }
            else
            {
                context.Add(CreateAuditLog(entry, IsSoftDelete(entry) ? AuditOperation.Delete : AuditOperation.Update));
            }
        }
    }

    private async Task SaveInsertAuditAsync(DbContext context, CancellationToken ct)
    {
        foreach (var entry in _pendingInserts)
        {
            context.Add(CreateAuditLog(entry, AuditOperation.Insert));
        }

        _pendingInserts.Clear();
        _isSavingInsertAudit = true;
        try
        {
            await context.SaveChangesAsync(ct);
        }
        finally
        {
            _isSavingInsertAudit = false;
        }
    }

    private AuditLog CreateAuditLog(EntityEntry entry, string operation) => new()
    {
        AppUserId = currentUser.UserId,
        OccurredAt = clock.UtcNow,
        TableName = entry.Metadata.GetTableName() ?? entry.Metadata.ClrType.Name,
        RecordId = AuditValues.PrimaryKey(entry),
        Operation = operation,
        OldValues = operation == AuditOperation.Insert ? null : AuditValues.OldValues(entry, operation),
        NewValues = operation == AuditOperation.Delete ? null : AuditValues.NewValues(entry, operation),
        CorrelationId = _correlationId,
    };

    // SoftDeleteInterceptor has already turned the delete into IsActive: true → false.
    private static bool IsSoftDelete(EntityEntry entry) =>
        entry.Metadata.FindProperty(EntityColumns.IsActive) is not null
        && entry.Property(EntityColumns.IsActive) is { IsModified: true, OriginalValue: true, CurrentValue: false };
}
