using AutoHandel.Domain.Common;

namespace AutoHandel.Application.PurchaseSources;

/// <summary>One row of the purchase source list (portals, auctions, dealers, private sellers).</summary>
public sealed record PurchaseSourceListItem
{
    public required int PurchaseSourceId { get; init; }

    public required string Name { get; init; }

    public required PurchaseSourceType Type { get; init; }

    public decimal? CommissionPercent { get; init; }

    public string? Website { get; init; }
}
