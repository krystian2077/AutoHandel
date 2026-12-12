using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.Countries;
using AutoHandel.Infrastructure.Persistence;
using AutoHandel.Infrastructure.Persistence.Queries;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

/// <summary>Country list on the reference data from db/002 (18 countries, never changed by tests).</summary>
[Collection(DatabaseGroup.Name)]
[Trait("Category", "Integration")]
public sealed class CountryListQueryTests(TestDatabase database)
{
    [Fact]
    public async Task GetPageAsync_ZoneFilter_ReturnsOnlyCountriesOfThatZone()
    {
        var page = await GetPageAsync(new ListCriteria(Filters: ZoneFilter("2")));

        page.Items.Select(c => c.IsoCode).Should().Equal("NO", "CH");
    }

    [Fact]
    public async Task GetPageAsync_ZoneFilterNotANumber_IsIgnored()
    {
        var all = await GetPageAsync(new ListCriteria());

        var page = await GetPageAsync(new ListCriteria(Filters: ZoneFilter("1 OR 1=1")));

        page.TotalCount.Should().Be(all.TotalCount);
    }

    [Fact]
    public async Task GetPageAsync_SearchByIsoCode_FindsCountry()
    {
        var page = await GetPageAsync(new ListCriteria(Search: "JP"));

        page.Items.Should().ContainSingle().Which.Name.Should().Be("Japonia");
    }

    [Fact]
    public async Task GetPageAsync_SortByDutyRateDescending_PutsHighestRateFirst()
    {
        var page = await GetPageAsync(new ListCriteria(SortBy: nameof(CountryListItem.DefaultDutyRate), Descending: true, PageSize: 500));

        page.Items.Select(c => c.DefaultDutyRate).Should().BeInDescendingOrder();
    }

    private static Dictionary<string, string> ZoneFilter(string value) => new() { [CountryListFilters.Zone] = value };

    private Task<PagedResult<CountryListItem>> GetPageAsync(ListCriteria criteria)
    {
        var options = new DbContextOptionsBuilder<AutoHandelDbContext>().UseSqlServer(database.ConnectionString).Options;
        return new CountryListQuery(new AutoHandelDbContext(options)).GetPageAsync(criteria, CancellationToken.None);
    }
}
