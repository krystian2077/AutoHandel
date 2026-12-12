using System.Globalization;
using System.Linq.Expressions;
using AutoHandel.Application.Common.Lists;
using Microsoft.EntityFrameworkCore;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>
/// Template Method for every list: GetPageAsync fixes the order of the steps (projection, search, filters,
/// count, sort, page) and a concrete list fills in only what differs: the projection, the searched columns,
/// the filters and the sortable columns. Everything is composed on IQueryable, so it all runs in SQL.
/// </summary>
public abstract class ListQueryBase<TEntity, TItem>(AutoHandelDbContext db) : IListQuery<TItem>
    where TEntity : class
{
    private const int MaxPageSize = 500;

    /// <summary>Entity → list row. An Expression (a description of code), so EF Core can turn it into SELECT.</summary>
    protected abstract Expression<Func<TEntity, TItem>> Projection { get; }

    /// <summary>
    /// White list of sortable columns: the key comes from the screen, the expression is ours. A key that is not
    /// here falls back to DefaultSort, so text from the UI never becomes part of the SQL.
    /// </summary>
    protected abstract IReadOnlyDictionary<string, Expression<Func<TItem, object?>>> SortColumns { get; }

    /// <summary>Key in SortColumns used when the screen asks for nothing or for an unknown column.</summary>
    protected abstract string DefaultSort { get; }

    /// <summary>Where for the search box; the text is already trimmed and not empty.</summary>
    protected abstract IQueryable<TItem> ApplySearch(IQueryable<TItem> items, string search);

    /// <summary>Where for the list's own filters (key → value from the screen). No filters by default.</summary>
    protected virtual IQueryable<TItem> ApplyFilters(IQueryable<TItem> items, IReadOnlyDictionary<string, string> filters) =>
        items;

    /// <summary>
    /// Reads an enum filter sent as the number of the value (e.g. "2"). Anything else, such as text typed into
    /// the request or a number outside the enum, means "no filter" instead of an error or a query on it.
    /// </summary>
    protected static bool TryGetEnumFilter<TEnum>(IReadOnlyDictionary<string, string> filters, string key, out TEnum value)
        where TEnum : struct, Enum
    {
        value = default;
        return filters.TryGetValue(key, out var text)
            && byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out _)
            && Enum.TryParse(text, out value)
            && Enum.IsDefined(value);
    }

    public async Task<PagedResult<TItem>> GetPageAsync(ListCriteria criteria, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var items = db.Set<TEntity>().AsNoTracking().Select(Projection);
        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            items = ApplySearch(items, criteria.Search.Trim());
        }

        if (criteria.Filters is { Count: > 0 })
        {
            items = ApplyFilters(items, criteria.Filters);
        }

        var totalCount = await items.CountAsync(ct);
        var page = Math.Max(1, criteria.Page);
        var pageSize = Math.Clamp(criteria.PageSize, 1, MaxPageSize);
        var rows = await Sort(items, criteria)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<TItem>(rows, totalCount, page, pageSize);
    }

    // The default column is added as a second key, so rows with equal values keep a stable order between pages.
    private IOrderedQueryable<TItem> Sort(IQueryable<TItem> items, ListCriteria criteria)
    {
        var column = criteria.SortBy is not null && SortColumns.TryGetValue(criteria.SortBy, out var chosen)
            ? chosen
            : SortColumns[DefaultSort];
        var sorted = criteria.Descending ? items.OrderByDescending(column) : items.OrderBy(column);
        return sorted.ThenBy(SortColumns[DefaultSort]);
    }
}
