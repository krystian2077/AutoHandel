namespace AutoHandel.Application.Abstractions;

/// <summary>
/// Current time as a port, so handlers never call DateTime.Now directly and tests can use a fixed date.
/// Implemented in Infrastructure (SystemClock).
/// </summary>
public interface IClock
{
    /// <summary>Timestamp stored in the database (CreatedAt, UpdatedAt are UTC).</summary>
    DateTime UtcNow { get; }

    /// <summary>Business date in Poland: purchase date, tax deadlines, days in stock.</summary>
    DateOnly Today { get; }
}
