using System.Linq.Expressions;
using AutoHandel.Application.CompanySettings;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>Company settings list (key-value pairs) with search by key, value and description.</summary>
public sealed class CompanySettingListQuery(AutoHandelDbContext db) : ListQueryBase<CompanySetting, CompanySettingListItem>(db)
{
    protected override Expression<Func<CompanySetting, CompanySettingListItem>> Projection => s => new CompanySettingListItem
    {
        CompanySettingId = s.CompanySettingId,
        SettingKey = s.SettingKey,
        SettingValue = s.SettingValue,
        Description = s.Description,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<CompanySettingListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<CompanySettingListItem, object?>>>
        {
            [nameof(CompanySettingListItem.SettingKey)] = s => s.SettingKey,
            [nameof(CompanySettingListItem.Description)] = s => s.Description,
        };

    protected override string DefaultSort => nameof(CompanySettingListItem.SettingKey);

    protected override IQueryable<CompanySettingListItem> ApplySearch(IQueryable<CompanySettingListItem> items, string search) =>
        items.Where(s => s.SettingKey.Contains(search)
            || (s.SettingValue != null && s.SettingValue.Contains(search))
            || (s.Description != null && s.Description.Contains(search)));
}
