namespace AutoHandel.Application.Abstractions;

/// <summary>
/// Saves all changes of one use case at once: the purchase, the new vehicle status and the document number
/// are written together or not at all. Implemented in Infrastructure over the DbContext.
/// </summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);
}
