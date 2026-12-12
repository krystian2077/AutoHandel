using System.Linq.Expressions;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.Customers;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>
/// Customer list. The projection reads only "is a PESEL stored" (Pesel != null), never the encrypted bytes,
/// so the list cannot leak or decrypt it (ADR-018). Searching by PESEL comes later through PeselHash.
/// </summary>
public sealed class CustomerListQuery(AutoHandelDbContext db) : ListQueryBase<Customer, CustomerListItem>(db)
{
    // Company: its name. Person: "last name first name", so people sort by surname like in a paper register.
    protected override Expression<Func<Customer, CustomerListItem>> Projection => c => new CustomerListItem
    {
        CustomerId = c.CustomerId,
        DisplayName = c.IsCompany ? c.CompanyName! : (c.FirstName == null ? c.LastName! : c.LastName + " " + c.FirstName),
        IsCompany = c.IsCompany,
        Nip = c.Nip,
        HasPesel = c.Pesel != null,
        City = c.City,
        Phone = c.Phone,
        Email = c.Email,
        GdprConsent = c.GdprConsent,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<CustomerListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<CustomerListItem, object?>>>
        {
            [nameof(CustomerListItem.DisplayName)] = c => c.DisplayName,
            [nameof(CustomerListItem.IsCompany)] = c => c.IsCompany,
            [nameof(CustomerListItem.Nip)] = c => c.Nip,
            [nameof(CustomerListItem.City)] = c => c.City,
            [nameof(CustomerListItem.Phone)] = c => c.Phone,
            [nameof(CustomerListItem.Email)] = c => c.Email,
            [nameof(CustomerListItem.GdprConsent)] = c => c.GdprConsent,
        };

    protected override string DefaultSort => nameof(CustomerListItem.DisplayName);

    // NIP is stored as 10 digits, so dashes typed by the user ("123-456-32-18") are removed before searching.
    protected override IQueryable<CustomerListItem> ApplySearch(IQueryable<CustomerListItem> items, string search)
    {
        var digits = search.Replace("-", string.Empty, StringComparison.Ordinal);
        return items.Where(c => c.DisplayName.Contains(search)
            || (c.Nip != null && c.Nip.Contains(digits))
            || (c.City != null && c.City.Contains(search))
            || (c.Phone != null && c.Phone.Contains(search))
            || (c.Email != null && c.Email.Contains(search)));
    }

    protected override IQueryable<CustomerListItem> ApplyFilters(
        IQueryable<CustomerListItem> items, IReadOnlyDictionary<string, string> filters) =>
        filters.TryGetValue(ListFilterKeys.Kind, out var kind) switch
        {
            true when kind == CustomerListFilters.Company => items.Where(c => c.IsCompany),
            true when kind == CustomerListFilters.Person => items.Where(c => !c.IsCompany),
            _ => items,
        };
}
