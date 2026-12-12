using AutoHandel.Domain.Common;

namespace AutoHandel.Application.Countries;

/// <summary>One row of the country list.</summary>
public sealed record CountryListItem
{
    public required int CountryId { get; init; }

    public required string Name { get; init; }

    public required string IsoCode { get; init; }

    public required CountryZone Zone { get; init; }

    public required string CurrencyCode { get; init; }

    public required decimal DefaultDutyRate { get; init; }
}
