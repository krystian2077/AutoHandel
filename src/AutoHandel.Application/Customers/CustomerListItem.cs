namespace AutoHandel.Application.Customers;

/// <summary>
/// One row of the customer list. DisplayName is the company name or "last name first name".
/// The PESEL itself is never read for the list: HasPesel only says whether one is stored, and the screen
/// shows a mask (ADR-018), so the list never decrypts personal data.
/// </summary>
public sealed record CustomerListItem
{
    public required int CustomerId { get; init; }

    public required string DisplayName { get; init; }

    public required bool IsCompany { get; init; }

    public string? Nip { get; init; }

    public required bool HasPesel { get; init; }

    public string? City { get; init; }

    public string? Phone { get; init; }

    public string? Email { get; init; }

    public required bool GdprConsent { get; init; }
}
