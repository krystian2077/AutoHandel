using AutoHandel.Application.Abstractions;
using AutoHandel.Application.Brands;
using AutoHandel.Application.Common.Lists;
using AutoHandel.Infrastructure.Persistence;
using AutoHandel.Infrastructure.Persistence.Queries;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
// Aliases: the entity ServiceProvider (a workshop) would clash with the DI ServiceProvider.
using Brand = AutoHandel.Domain.Entities.Brand;
using VehicleModel = AutoHandel.Domain.Entities.VehicleModel;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

/// <summary>
/// Brand list on the real test database. The database is shared by all tests, so each test creates brands
/// with its own unique prefix and searches for that prefix: other rows never disturb the assertions.
/// </summary>
[Collection(DatabaseGroup.Name)]
[Trait("Category", "Integration")]
public sealed class BrandListQueryTests(TestDatabase database)
{
    [Fact]
    public async Task GetPageAsync_ActiveBrandWithModels_ReturnsActiveModelCount()
    {
        var prefix = UniquePrefix();
        await SeedAsync(new Brand
        {
            Name = prefix + "Audi",
            CountryOfOrigin = "Niemcy",
            VehicleModels = [new VehicleModel { Name = "A4" }, new VehicleModel { Name = "A6" }],
        });

        var page = await GetPageAsync(new ListCriteria(Search: prefix));

        page.Items.Should().ContainSingle().Which.Should().Match<BrandListItem>(b => b.CountryOfOrigin == "Niemcy" && b.ModelCount == 2);
    }

    [Fact]
    public async Task GetPageAsync_ArchivedBrand_IsNotListed()
    {
        var prefix = UniquePrefix();
        var brand = new Brand { Name = prefix + "Old" };
        await SeedAsync(brand);
        await ArchiveAsync(brand.BrandId);

        var page = await GetPageAsync(new ListCriteria(Search: prefix));

        page.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task GetPageAsync_SearchByCountry_ReturnsOnlyMatchingBrands()
    {
        var prefix = UniquePrefix();
        await SeedBrandsAsync(prefix, ("A", "Japonia"), ("B", "Niemcy"));

        var page = await GetPageAsync(new ListCriteria(Search: prefix + "-Jap"));

        page.Items.Select(b => b.Name).Should().Equal(prefix + "A");
    }

    [Theory]
    [InlineData(false, new[] { "A", "B", "C" })]
    [InlineData(true, new[] { "C", "B", "A" })]
    public async Task GetPageAsync_SortByName_ReturnsRowsInOrder(bool descending, string[] expected)
    {
        var prefix = UniquePrefix();
        await SeedBrandsAsync(prefix, ("B", null), ("C", null), ("A", null));

        var page = await GetPageAsync(new ListCriteria(Search: prefix, SortBy: nameof(BrandListItem.Name), Descending: descending));

        page.Items.Select(b => b.Name[prefix.Length..]).Should().Equal(expected);
    }

    [Fact]
    public async Task GetPageAsync_UnknownSortColumn_FallsBackToName()
    {
        var prefix = UniquePrefix();
        await SeedBrandsAsync(prefix, ("B", null), ("A", null));

        var page = await GetPageAsync(new ListCriteria(Search: prefix, SortBy: "Name; DROP TABLE Brand"));

        page.Items.Select(b => b.Name[prefix.Length..]).Should().Equal("A", "B");
    }

    [Fact]
    public async Task GetPageAsync_SecondPage_ReturnsRemainingRowsAndTotalCount()
    {
        var prefix = UniquePrefix();
        await SeedBrandsAsync(prefix, ("A", null), ("B", null), ("C", null));

        var page = await GetPageAsync(new ListCriteria(Search: prefix, Page: 2, PageSize: 2));

        page.Items.Select(b => b.Name[prefix.Length..]).Should().Equal("C");
        page.TotalCount.Should().Be(3);
        page.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetPageAsync_ManyBrandsWithModels_SendsCountAndPageQueriesOnly()
    {
        var prefix = UniquePrefix();
        await SeedAsync(new Brand { Name = prefix + "A", VehicleModels = [new VehicleModel { Name = "X" }] });
        await SeedAsync(new Brand { Name = prefix + "B", VehicleModels = [new VehicleModel { Name = "Y" }] });
        var counter = new CommandCounter();

        await GetPageAsync(new ListCriteria(Search: prefix), counter);

        counter.Count.Should().Be(2, "one COUNT and one page query; model counts are a subquery, not one query per brand (N+1)");
    }

    // Short unique prefix (Brand.Name is nvarchar(60)); the country gets it too, so search by country can be tested.
    private static string UniquePrefix() => $"T{Guid.NewGuid():N}"[..9];

    private Task<PagedResult<BrandListItem>> GetPageAsync(ListCriteria criteria, CommandCounter? counter = null)
    {
        var options = new DbContextOptionsBuilder<AutoHandelDbContext>()
            .UseSqlServer(database.ConnectionString)
            .AddInterceptors(counter ?? new CommandCounter())
            .Options;
        return new BrandListQuery(new AutoHandelDbContext(options)).GetPageAsync(criteria, CancellationToken.None);
    }

    private async Task SeedBrandsAsync(string prefix, params (string Name, string? Country)[] brands)
    {
        foreach (var (name, country) in brands)
        {
            await SeedAsync(new Brand { Name = prefix + name, CountryOfOrigin = country is null ? null : prefix + "-" + country });
        }
    }

    // Saved through the real infrastructure: the interceptors mark new rows active and fill the timestamps.
    private Task SeedAsync(Brand brand) => SaveAsync(db => db.Brands.Add(brand));

    // Archived the way the app does it: Remove becomes IsActive = 0 (soft delete interceptor).
    private Task ArchiveAsync(int brandId) => SaveAsync(db => db.Brands.Remove(db.Brands.Single(b => b.BrandId == brandId)));

    private async Task SaveAsync(Action<AutoHandelDbContext> change)
    {
        await using var services = new ServiceCollection()
            .AddLogging()
            .AddInfrastructure(database.ConnectionString)
            .BuildServiceProvider();
        await using var scope = services.CreateAsyncScope();
        change(scope.ServiceProvider.GetRequiredService<AutoHandelDbContext>());
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
