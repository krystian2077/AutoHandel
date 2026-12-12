using AutoHandel.Application.Brands;

namespace AutoHandel.Application.Abstractions;

/// <summary>
/// Port for reading the brand list. Application says what it needs; Infrastructure writes the LINQ query,
/// so Application does not depend on EF Core (dependency rule, checked by the architecture tests).
/// </summary>
public interface IBrandListQuery
{
    Task<IReadOnlyList<BrandListItem>> GetAsync(CancellationToken ct);
}
