using System.Linq.Expressions;
using AutoHandel.Application.Branches;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>Branch list with search by name, city and NIP.</summary>
public sealed class BranchListQuery(AutoHandelDbContext db) : ListQueryBase<Branch, BranchListItem>(db)
{
    protected override Expression<Func<Branch, BranchListItem>> Projection => b => new BranchListItem
    {
        BranchId = b.BranchId,
        Name = b.Name,
        Nip = b.Nip,
        City = b.City,
        Street = b.Street,
        NumberingPrefix = b.NumberingPrefix,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<BranchListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<BranchListItem, object?>>>
        {
            [nameof(BranchListItem.Name)] = b => b.Name,
            [nameof(BranchListItem.Nip)] = b => b.Nip,
            [nameof(BranchListItem.City)] = b => b.City,
            [nameof(BranchListItem.NumberingPrefix)] = b => b.NumberingPrefix,
        };

    protected override string DefaultSort => nameof(BranchListItem.Name);

    protected override IQueryable<BranchListItem> ApplySearch(IQueryable<BranchListItem> items, string search) =>
        items.Where(b => b.Name.Contains(search)
            || (b.City != null && b.City.Contains(search))
            || (b.Nip != null && b.Nip.Contains(search)));
}
