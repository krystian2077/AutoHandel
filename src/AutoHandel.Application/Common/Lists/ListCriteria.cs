namespace AutoHandel.Application.Common.Lists;

/// <summary>
/// What a list screen asks for: search text, filters, sort column and direction, page.
/// One mechanism for every list meets the course requirement "filtering and sorting in all tables";
/// Infrastructure turns it into Where, OrderBy, Skip and Take over a projection.
/// </summary>
public sealed record ListCriteria(
    string? Search = null,
    string? SortBy = null,
    bool Descending = false,
    int Page = 1,
    int PageSize = 50,
    IReadOnlyDictionary<string, string>? Filters = null);
