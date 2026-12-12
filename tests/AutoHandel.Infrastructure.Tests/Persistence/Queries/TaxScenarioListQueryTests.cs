using AutoHandel.Application.Common.Lists;
using AutoHandel.Application.TaxScenarios;
using AutoHandel.Infrastructure.Persistence.Queries;
using AwesomeAssertions;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

/// <summary>Tax scenarios from the reference data (db/002): Z1–Z9 purchase, S1–S5 sale.</summary>
[Collection(DatabaseGroup.Name)]
[Trait("Category", "Integration")]
public sealed class TaxScenarioListQueryTests(TestDatabase database)
{
    [Fact]
    public async Task GetPageAsync_SaleFilter_ReturnsSaleScenariosByCode()
    {
        var page = await GetPageAsync(new ListCriteria(Filters: new Dictionary<string, string> { [ListFilterKeys.Kind] = "2" }));

        page.Items.Select(t => t.Code).Should().Equal("S1", "S2", "S3", "S4", "S5");
    }

    [Fact]
    public async Task GetPageAsync_NoCriteria_ReturnsAllScenariosSortedByCode()
    {
        var page = await GetPageAsync(new ListCriteria());

        page.TotalCount.Should().Be(14);
        page.Items[0].Code.Should().Be("S1");
    }

    private Task<PagedResult<TaxScenarioListItem>> GetPageAsync(ListCriteria criteria) =>
        new TaxScenarioListQuery(database.CreateContext()).GetPageAsync(criteria, CancellationToken.None);
}
