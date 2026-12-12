using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.Customers;
using AutoHandel.Infrastructure.Persistence.Queries;
using AwesomeAssertions;
using Customer = AutoHandel.Domain.Entities.Customer;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

[Collection(DatabaseGroup.Name)]
[Trait("Category", "Integration")]
public sealed class CustomerListQueryTests(TestDatabase database)
{
    [Fact]
    public async Task GetPageAsync_PersonAndCompany_BuildsDisplayNames()
    {
        var prefix = TestDatabaseExtensions.UniquePrefix();
        await SeedAsync(Person(prefix + "Nowak", "Jan"), Person(prefix + "Kowalska", null), Company(prefix + "Auto Sp. z o.o."));

        var page = await GetPageAsync(new ListCriteria(Search: prefix));

        page.Items.Select(c => c.DisplayName).Should().Equal(prefix + "Auto Sp. z o.o.", prefix + "Kowalska", prefix + "Nowak Jan");
    }

    [Fact]
    public async Task GetPageAsync_PersonWithPesel_ReportsOnlyThatPeselExists()
    {
        var prefix = TestDatabaseExtensions.UniquePrefix();
        var withPesel = Person(prefix + "A", null);
        withPesel.Pesel = [1, 2, 3, 4];
        await SeedAsync(withPesel, Person(prefix + "B", null));

        var page = await GetPageAsync(new ListCriteria(Search: prefix));

        page.Items.Select(c => c.HasPesel).Should().Equal(true, false);
    }

    [Theory]
    [InlineData(CustomerListFilters.Company, true)]
    [InlineData(CustomerListFilters.Person, false)]
    public async Task GetPageAsync_KindFilter_ReturnsOnlyThatKind(string kind, bool isCompany)
    {
        var prefix = TestDatabaseExtensions.UniquePrefix();
        await SeedAsync(Person(prefix + "Nowak", "Jan"), Company(prefix + "Firma"));

        var page = await GetPageAsync(new ListCriteria(Search: prefix, Filters: new Dictionary<string, string> { [ListFilterKeys.Kind] = kind }));

        page.Items.Should().ContainSingle().Which.IsCompany.Should().Be(isCompany);
    }

    [Fact]
    public async Task GetPageAsync_SearchNipWithDashes_FindsCustomer()
    {
        var prefix = TestDatabaseExtensions.UniquePrefix();
        var nip = Random.Shared.NextInt64(1_000_000_000, 9_999_999_999).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var company = Company(prefix + "Firma");
        company.Nip = nip;
        await SeedAsync(company);

        var page = await GetPageAsync(new ListCriteria(Search: $"{nip[..3]}-{nip[3..6]}-{nip[6..8]}-{nip[8..]}"));

        page.Items.Should().ContainSingle().Which.DisplayName.Should().Be(prefix + "Firma");
    }

    private static Customer Person(string lastName, string? firstName) => new() { LastName = lastName, FirstName = firstName };

    private static Customer Company(string name) => new() { IsCompany = true, CompanyName = name };

    private Task SeedAsync(params Customer[] customers) => database.SaveAsync(db => db.Customers.AddRange(customers));

    private Task<PagedResult<CustomerListItem>> GetPageAsync(ListCriteria criteria) =>
        new CustomerListQuery(database.CreateContext()).GetPageAsync(criteria, CancellationToken.None);
}
