using System.Diagnostics.CodeAnalysis;
using AutoHandel.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoHandel.Infrastructure.Persistence;

// Hand-written part of the scaffolded context. db/scaffold.ps1 overwrites AutoHandelDbContext.cs,
// but never this file, so EF configuration added here survives every re-scaffold.
public partial class AutoHandelDbContext
{
    [SuppressMessage("Performance", "CA1822:Mark members as static",
        Justification = "Implements the instance partial method declared in the scaffolded file.")]
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        AddSoftDeleteFilters(modelBuilder);
    }

    // Soft delete: rows with IsActive = 0 are hidden from every query.
    // Use IgnoreQueryFilters() where deleted rows are needed (e.g. history, restore).
    // AuditLog has no IsActive: audit entries are never deleted.
    private static void AddSoftDeleteFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Attachment>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Branch>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Brand>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<CalendarEvent>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<CashTransaction>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<CompanySetting>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Complaint>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<CostCategory>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Country>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Customer>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<CustomerInquiry>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<FixedCost>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Location>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Notification>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Payment>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<PriceHistory>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Purchase>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<PurchaseSource>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<RegistrationStep>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Reservation>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<SalesDocument>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<SalesTarget>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<ServiceProvider>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<ServiceTask>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Settlement>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<TaxScenario>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<TradeIn>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<Vehicle>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<VehicleCost>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<VehicleModel>().HasQueryFilter(e => e.IsActive);
        modelBuilder.Entity<VehiclePhoto>().HasQueryFilter(e => e.IsActive);
    }
}
