using System.Globalization;
using AutoHandel.Application.Abstractions;
using AutoHandel.Infrastructure.Persistence;
using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
// Only Brand: the entity ServiceProvider (a workshop) would clash with the DI ServiceProvider.
using Brand = AutoHandel.Domain.Entities.Brand;

namespace AutoHandel.Infrastructure.Tests.Persistence;

[Collection(DatabaseGroup.Name)]
[Trait("Category", "Integration")]
public sealed class SoftDeleteAndAuditTests(TestDatabase database)
{
    [Fact]
    public async Task SaveChangesAsync_DeletedEntity_SetsIsActiveFalseAndWritesAudit()
    {
        await using var services = BuildServices();
        var brandId = await AddBrandAsync(services);

        await RunInScopeAsync(services, async (db, unitOfWork) =>
        {
            db.Brands.Remove(await db.Brands.SingleAsync(b => b.BrandId == brandId));
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
        });

        await RunInScopeAsync(services, async (db, _) =>
        {
            var brand = await db.Brands.IgnoreQueryFilters().SingleAsync(b => b.BrandId == brandId);
            brand.IsActive.Should().BeFalse();
            brand.UpdatedAt.Should().NotBeNull();
            (await db.Brands.AnyAsync(b => b.BrandId == brandId)).Should().BeFalse("the query filter hides it");
            (await AuditOperationsAsync(db, brandId)).Should().Equal("I", "D");
        });
    }

    [Fact]
    public async Task SaveChangesAsync_ModifiedEntity_SetsUpdatedAtAndAuditsOnlyChangedColumn()
    {
        await using var services = BuildServices();
        var brandId = await AddBrandAsync(services);

        await RunInScopeAsync(services, async (db, unitOfWork) =>
        {
            var brand = await db.Brands.SingleAsync(b => b.BrandId == brandId);
            brand.CountryOfOrigin = "DE";
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
        });

        await RunInScopeAsync(services, async (db, _) =>
        {
            var recordId = brandId.ToString(CultureInfo.InvariantCulture);
            var update = await db.AuditLogs.SingleAsync(a => a.RecordId == recordId && a.Operation == "U");
            update.NewValues.Should().Contain("CountryOfOrigin").And.NotContain("\"Name\"");
            (await db.Brands.SingleAsync(b => b.BrandId == brandId)).UpdatedAt.Should().NotBeNull();
        });
    }

    private ServiceProvider BuildServices() =>
        new ServiceCollection()
            .AddLogging()
            .AddInfrastructure(database.ConnectionString)
            .BuildServiceProvider();

    // Each step in its own scope, like the dispatcher does: a fresh DbContext per use case.
    private static async Task RunInScopeAsync(ServiceProvider services, Func<AutoHandelDbContext, IUnitOfWork, Task> action)
    {
        await using var scope = services.CreateAsyncScope();
        await action(
            scope.ServiceProvider.GetRequiredService<AutoHandelDbContext>(),
            scope.ServiceProvider.GetRequiredService<IUnitOfWork>());
    }

    private static async Task<int> AddBrandAsync(ServiceProvider services)
    {
        var brand = new Brand { Name = $"Test-{Guid.NewGuid():N}"[..20] };
        await RunInScopeAsync(services, async (db, unitOfWork) =>
        {
            db.Brands.Add(brand);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
        });
        return brand.BrandId;
    }

    private static Task<List<string>> AuditOperationsAsync(AutoHandelDbContext db, int brandId)
    {
        var recordId = brandId.ToString(CultureInfo.InvariantCulture);
        return db.AuditLogs
            .Where(a => a.TableName == "Brand" && a.RecordId == recordId)
            .OrderBy(a => a.AuditLogId)
            .Select(a => a.Operation)
            .ToListAsync();
    }
}
