using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.ServiceProviders;
using AutoHandel.Domain.Common;
using AutoHandel.Infrastructure.Persistence.Queries;
using AwesomeAssertions;
using ServiceProvider = AutoHandel.Domain.Entities.ServiceProvider;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

[Collection(DatabaseGroup.Name)]
[Trait("Category", "Integration")]
public sealed class ServiceProviderListQueryTests(TestDatabase database)
{
    [Fact]
    public async Task GetPageAsync_SpecializationFilter_ReturnsOnlyThatSpecialization()
    {
        var prefix = TestDatabaseExtensions.UniquePrefix();
        await SeedAsync(Provider(prefix + "Agencja", ServiceProviderSpecialization.CustomsAgency), Provider(prefix + "Warsztat", ServiceProviderSpecialization.Mechanic));

        var page = await GetPageAsync(new ListCriteria(Search: prefix, Filters: Filter("5")));

        page.Items.Should().ContainSingle().Which.Specialization.Should().Be(ServiceProviderSpecialization.CustomsAgency);
    }

    [Theory]
    [InlineData("99")]
    [InlineData("mechanic")]
    public async Task GetPageAsync_SpecializationFilterNotAValue_IsIgnored(string value)
    {
        var prefix = TestDatabaseExtensions.UniquePrefix();
        await SeedAsync(Provider(prefix + "A", ServiceProviderSpecialization.Mechanic), Provider(prefix + "B", ServiceProviderSpecialization.Transport));

        var page = await GetPageAsync(new ListCriteria(Search: prefix, Filters: Filter(value)));

        page.TotalCount.Should().Be(2);
    }

    private static Dictionary<string, string> Filter(string value) => new() { [ListFilterKeys.Specialization] = value };

    private static ServiceProvider Provider(string name, ServiceProviderSpecialization specialization) =>
        new() { Name = name, Specialization = (byte)specialization };

    private Task SeedAsync(params ServiceProvider[] providers) => database.SaveAsync(db => db.ServiceProviders.AddRange(providers));

    private Task<PagedResult<ServiceProviderListItem>> GetPageAsync(ListCriteria criteria) =>
        new ServiceProviderListQuery(database.CreateContext()).GetPageAsync(criteria, CancellationToken.None);
}
