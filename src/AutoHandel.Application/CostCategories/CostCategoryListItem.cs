namespace AutoHandel.Application.CostCategories;

/// <summary>One row of the cost category list (transport, repair, excise...).</summary>
public sealed record CostCategoryListItem
{
    public required int CostCategoryId { get; init; }

    public required string Name { get; init; }

    public required bool IsTax { get; init; }

    public required bool IncludedInMargin { get; init; }

    public required short SortOrder { get; init; }
}
