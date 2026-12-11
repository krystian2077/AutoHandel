using AutoHandel.Application.Abstractions;

namespace AutoHandel.Infrastructure.Time;

/// <summary>The real clock. Tests replace IClock with a fixed date.</summary>
public sealed class SystemClock : IClock
{
    // Business dates (purchase date, tax deadlines) follow Polish time, not UTC: at 00:30 in Poland
    // it is still the previous day in UTC.
    private static readonly TimeZoneInfo _poland = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    public DateTime UtcNow => DateTime.UtcNow;

    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _poland));
}
