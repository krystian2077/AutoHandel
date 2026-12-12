using System.Linq.Expressions;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.ServiceProviders;
using AutoHandel.Domain.Common;
using AutoHandel.Domain.Entities;

namespace AutoHandel.Infrastructure.Persistence.Queries;

/// <summary>Service provider list with search by name, city, NIP and phone and a filter by specialization.</summary>
public sealed class ServiceProviderListQuery(AutoHandelDbContext db)
    : ListQueryBase<ServiceProvider, ServiceProviderListItem>(db)
{
    protected override Expression<Func<ServiceProvider, ServiceProviderListItem>> Projection => s => new ServiceProviderListItem
    {
        ServiceProviderId = s.ServiceProviderId,
        Name = s.Name,
        Specialization = (ServiceProviderSpecialization)s.Specialization,
        Nip = s.Nip,
        City = s.City,
        Phone = s.Phone,
        Rating = s.Rating,
    };

    protected override IReadOnlyDictionary<string, Expression<Func<ServiceProviderListItem, object?>>> SortColumns { get; } =
        new Dictionary<string, Expression<Func<ServiceProviderListItem, object?>>>
        {
            [nameof(ServiceProviderListItem.Name)] = s => s.Name,
            [nameof(ServiceProviderListItem.Specialization)] = s => s.Specialization,
            [nameof(ServiceProviderListItem.Nip)] = s => s.Nip,
            [nameof(ServiceProviderListItem.City)] = s => s.City,
            [nameof(ServiceProviderListItem.Phone)] = s => s.Phone,
            [nameof(ServiceProviderListItem.Rating)] = s => s.Rating,
        };

    protected override string DefaultSort => nameof(ServiceProviderListItem.Name);

    protected override IQueryable<ServiceProviderListItem> ApplySearch(IQueryable<ServiceProviderListItem> items, string search)
    {
        var digits = search.Replace("-", string.Empty, StringComparison.Ordinal);
        return items.Where(s => s.Name.Contains(search)
            || (s.City != null && s.City.Contains(search))
            || (s.Nip != null && s.Nip.Contains(digits))
            || (s.Phone != null && s.Phone.Contains(search)));
    }

    protected override IQueryable<ServiceProviderListItem> ApplyFilters(
        IQueryable<ServiceProviderListItem> items, IReadOnlyDictionary<string, string> filters) =>
        TryGetEnumFilter<ServiceProviderSpecialization>(filters, ListFilterKeys.Specialization, out var specialization)
            ? items.Where(s => s.Specialization == specialization)
            : items;
}
