namespace AutoHandel.Application.Brands;

/// <summary>
/// One row of the brand list (lecture: XxxForView). Only the columns the list shows, never the entity.
/// Init properties instead of a positional record: EF Core can add Where and OrderBy after a projection
/// only when the projection sets properties (object initializer), not constructor arguments.
/// </summary>
public sealed record BrandListItem
{
    public required int BrandId { get; init; }

    public required string Name { get; init; }

    public string? CountryOfOrigin { get; init; }

    public required int ModelCount { get; init; }
}
