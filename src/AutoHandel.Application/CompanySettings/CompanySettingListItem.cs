namespace AutoHandel.Application.CompanySettings;

/// <summary>One row of the company settings list (key-value pairs: company data, numbering, rates, margins).</summary>
public sealed record CompanySettingListItem
{
    public required int CompanySettingId { get; init; }

    public required string SettingKey { get; init; }

    public string? SettingValue { get; init; }

    public string? Description { get; init; }
}
