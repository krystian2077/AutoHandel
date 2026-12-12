namespace AutoHandel.Application.Brands;

/// <summary>
/// One row of the brand list (lecture: XxxForView). Only the columns the list shows, never the entity:
/// the view cannot change data by accident and the SQL reads only these columns.
/// </summary>
public sealed record BrandListItem(int BrandId, string Name, string? CountryOfOrigin, int ModelCount);
