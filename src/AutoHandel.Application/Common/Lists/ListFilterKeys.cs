namespace AutoHandel.Application.Common.Lists;

/// <summary>
/// Filter keys used by several lists. A filter on a code list (enum) sends the number of the enum value,
/// e.g. Type = "2" for an auction, so the query can parse it without knowing Polish labels.
/// </summary>
public static class ListFilterKeys
{
    public const string Type = "Type";
    public const string Specialization = "Specialization";
    public const string Kind = "Kind";
    public const string IsTax = "IsTax";
}
