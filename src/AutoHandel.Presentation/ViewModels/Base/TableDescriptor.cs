using System.Linq.Expressions;

namespace AutoHandel.Presentation.ViewModels.Base;

/// <summary>
/// Description of a list screen: its columns, filters and page size. The shared list view (DataListView)
/// builds headers and rows from it, so a new list needs a description, not a new page layout.
/// </summary>
public class TableDescriptor
{
    private readonly List<ColumnDescriptor> _columns = [];
    private readonly List<FilterDescriptor> _filters = [];

    public IReadOnlyList<ColumnDescriptor> Columns => _columns;

    public IReadOnlyList<FilterDescriptor> Filters => _filters;

    public int PageSize { get; init; } = 20;

    protected void AddColumn(ColumnDescriptor column) => _columns.Add(column);

    protected void AddFilter(FilterDescriptor filter) => _filters.Add(filter);
}

/// <summary>Typed builder: columns are named by a lambda (b => b.Name), so a typo is a build error.</summary>
public sealed class TableDescriptor<TItem> : TableDescriptor
{
    /// <param name="property">Property of the list row shown in the column; its name is also the sort key.</param>
    /// <param name="header">Column header (from AppResources).</param>
    /// <param name="weight">Relative width: a column with weight 2 is twice as wide as one with weight 1.</param>
    /// <param name="format">Optional .NET format, e.g. "{0:N2}".</param>
    /// <param name="display">Optional value → text, e.g. zone number → "UE".</param>
    public TableDescriptor<TItem> Column(
        Expression<Func<TItem, object?>> property,
        string header,
        double weight = 1,
        string? format = null,
        Func<object?, string?>? display = null)
    {
        AddColumn(new ColumnDescriptor(PropertyName(property), header, weight, format, display));
        return this;
    }

    public TableDescriptor<TItem> Filter(string key, string label, IReadOnlyList<FilterOption> options)
    {
        AddFilter(new FilterDescriptor(key, label, options));
        return this;
    }

    // b => b.Name is a MemberExpression; b => b.ModelCount (int boxed to object) is wrapped in a Convert.
    private static string PropertyName(Expression<Func<TItem, object?>> property) =>
        property.Body switch
        {
            MemberExpression member => member.Member.Name,
            UnaryExpression { Operand: MemberExpression member } => member.Member.Name,
            _ => throw new ArgumentException("Use a property of the list row, e.g. b => b.Name.", nameof(property)),
        };
}

/// <summary>One column: Key is the property name (binding path and sort key).</summary>
public sealed record ColumnDescriptor(
    string Key, string Header, double Weight, string? Format, Func<object?, string?>? Display);

/// <summary>One filter of a list; the first option usually means "all" (Value = null).</summary>
public sealed record FilterDescriptor(string Key, string Label, IReadOnlyList<FilterOption> Options);

/// <summary>An option of a filter: Value goes to the query (null = no filter), Label is shown.</summary>
public sealed record FilterOption(string? Value, string Label);
