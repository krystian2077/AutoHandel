namespace AutoHandel.Application.Countries;

/// <summary>One row of the country list. Zone: 1 EU, 2 EFTA/EEA, 3 outside the EU (CK_Country_Zone).</summary>
public sealed record CountryListItem
{
    public required int CountryId { get; init; }

    public required string Name { get; init; }

    public required string IsoCode { get; init; }

    public required byte Zone { get; init; }

    public required string CurrencyCode { get; init; }

    public required decimal DefaultDutyRate { get; init; }
}
