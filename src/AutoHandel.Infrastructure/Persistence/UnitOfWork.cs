using AutoHandel.Application.Abstractions;

namespace AutoHandel.Infrastructure.Persistence;

/// <summary>
/// One save per use case, inside an explicit transaction. The transaction also covers the audit entries
/// of inserted rows, which AuditInterceptor writes in a second step (their ids exist only after the insert).
/// </summary>
public sealed class UnitOfWork(AutoHandelDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        // A multi-step use case (sale with trade-in) may already have opened its own transaction.
        if (db.Database.CurrentTransaction is not null)
        {
            await db.SaveChangesAsync(ct);
            return;
        }

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}
