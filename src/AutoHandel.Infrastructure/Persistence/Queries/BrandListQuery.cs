using AutoHandel.Application.Abstractions;
using AutoHandel.Application.Brands;
using Microsoft.EntityFrameworkCore;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>
/// LINQ for the brand list. Everything before ToListAsync is translated into one SQL statement:
/// archived brands are skipped by the soft delete filter, sorting uses the database collation (Polish),
/// and the model count is a subquery in the same statement, so there is no extra query per row (no N+1).
/// </summary>
public sealed class BrandListQuery(AutoHandelDbContext db) : IBrandListQuery
{
    public async Task<IReadOnlyList<BrandListItem>> GetAsync(CancellationToken ct) =>
        await db.Brands
            .AsNoTracking() // read only: EF does not keep copies of the rows for change tracking
            .OrderBy(b => b.Name)
            .Select(b => new BrandListItem(b.BrandId, b.Name, b.CountryOfOrigin, b.VehicleModels.Count))
            .ToListAsync(ct);
}
