using AutoHandel.Application.Abstractions;
using AutoHandel.Infrastructure.Persistence;
using AutoHandel.Infrastructure.Persistence.Queries;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
// Aliases: the entity ServiceProvider (a workshop) would clash with the DI ServiceProvider.
using Brand = AutoHandel.Domain.Entities.Brand;
using VehicleModel = AutoHandel.Domain.Entities.VehicleModel;

namespace AutoHandel.Infrastructure.Tests.Persistence.Queries;

[Collection(DatabaseGroup.Name)]
[Trait("Category", "Integration")]
public sealed class BrandListQueryTests(TestDatabase database)
{
    [Fact]
    public async Task GetAsync_ActiveBrandWithModels_ReturnsBrandWithActiveModelCount()
    {
        var name = UniqueName();
        await SeedAsync(new Brand
        {
            Name = name,
            CountryOfOrigin = "Niemcy",
            VehicleModels = [new VehicleModel { Name = "A4" }, new VehicleModel { Name = "A6" }],
        });

        var brands = await CreateQuery(new CommandCounter()).GetAsync(CancellationToken.None);

        brands.Should().ContainSingle(b => b.Name == name)
            .Which.Should().Match<Application.Brands.BrandListItem>(b => b.CountryOfOrigin == "Niemcy" && b.ModelCount == 2);
    }

    [Fact]
    public async Task GetAsync_ArchivedBrand_IsNotListed()
    {
        var name = UniqueName();
        var brand = new Brand { Name = name };
        await SeedAsync(brand);
        await ArchiveAsync(brand.BrandId);

        var brands = await CreateQuery(new CommandCounter()).GetAsync(CancellationToken.None);

        brands.Should().NotContain(b => b.Name == name);
    }

    [Fact]
    public async Task GetAsync_ManyBrandsWithModels_SendsOneSqlQuery()
    {
        await SeedAsync(new Brand { Name = UniqueName(), VehicleModels = [new VehicleModel { Name = "X" }] });
        await SeedAsync(new Brand { Name = UniqueName(), VehicleModels = [new VehicleModel { Name = "Y" }] });
        var counter = new CommandCounter();

        await CreateQuery(counter).GetAsync(CancellationToken.None);

        counter.Count.Should().Be(1, "model counts are a subquery, not one query per brand (N+1)");
    }

    private static string UniqueName() => $"Test-{Guid.NewGuid():N}"[..20];

    // The query gets a plain context with a command counter, like one dispatcher scope would get.
    private BrandListQuery CreateQuery(CommandCounter counter)
    {
        var options = new DbContextOptionsBuilder<AutoHandelDbContext>()
            .UseSqlServer(database.ConnectionString)
            .AddInterceptors(counter)
            .Options;
        return new BrandListQuery(new AutoHandelDbContext(options));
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
