namespace AutoHandel.Application.Branches;

/// <summary>One row of the branch list (company locations that issue their own documents).</summary>
public sealed record BranchListItem
{
    public required int BranchId { get; init; }

    public required string Name { get; init; }

    public string? Nip { get; init; }

    public string? City { get; init; }

    public string? Street { get; init; }

    public string? NumberingPrefix { get; init; }
}
