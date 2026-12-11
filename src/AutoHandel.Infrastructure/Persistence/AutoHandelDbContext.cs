using System;
using System.Collections.Generic;
using AutoHandel.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoHandel.Infrastructure.Persistence;

public partial class AutoHandelDbContext : DbContext
{
    public AutoHandelDbContext(DbContextOptions<AutoHandelDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Attachment> Attachments { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<CalendarEvent> CalendarEvents { get; set; }

    public virtual DbSet<CashTransaction> CashTransactions { get; set; }

    public virtual DbSet<CompanySetting> CompanySettings { get; set; }

    public virtual DbSet<Complaint> Complaints { get; set; }

    public virtual DbSet<CostCategory> CostCategories { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerInquiry> CustomerInquiries { get; set; }

    public virtual DbSet<FixedCost> FixedCosts { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PriceHistory> PriceHistories { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<PurchaseSource> PurchaseSources { get; set; }

    public virtual DbSet<RegistrationStep> RegistrationSteps { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<SalesDocument> SalesDocuments { get; set; }

    public virtual DbSet<SalesTarget> SalesTargets { get; set; }

    public virtual DbSet<ServiceProvider> ServiceProviders { get; set; }

    public virtual DbSet<ServiceTask> ServiceTasks { get; set; }

    public virtual DbSet<Settlement> Settlements { get; set; }

    public virtual DbSet<TaxScenario> TaxScenarios { get; set; }

    public virtual DbSet<TradeIn> TradeIns { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<VehicleCost> VehicleCosts { get; set; }

    public virtual DbSet<VehicleModel> VehicleModels { get; set; }

    public virtual DbSet<VehiclePhoto> VehiclePhotos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUser");

            entity.HasIndex(e => e.BranchId, "IX_AppUser_BranchId");

            entity.HasIndex(e => e.Login, "UQ_AppUser_Login").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AppUser_CreatedAt");
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.FullName).HasMaxLength(120);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_AppUser_IsActive");
            entity.Property(e => e.LastLoginAt).HasPrecision(0);
            entity.Property(e => e.LockedUntil).HasPrecision(0);
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Branch).WithMany(p => p.AppUsers)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_AppUser_Branch");
        });

        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.ToTable("Attachment");

            entity.HasIndex(e => e.VehicleId, "IX_Attachment_VehicleId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Attachment_CreatedAt");
            entity.Property(e => e.FileName).HasMaxLength(200);
            entity.Property(e => e.FilePath).HasMaxLength(400);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Attachment_IsActive");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Attachments)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attachment_Vehicle");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLog");

            entity.HasIndex(e => e.AppUserId, "IX_AuditLog_AppUserId");

            entity.HasIndex(e => new { e.TableName, e.RecordId }, "IX_AuditLog_TableName_RecordId");

            entity.Property(e => e.OccurredAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AuditLog_OccurredAt");
            entity.Property(e => e.Operation)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.RecordId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TableName)
                .HasMaxLength(128)
                .IsUnicode(false);

            entity.HasOne(d => d.AppUser).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.AppUserId)
                .HasConstraintName("FK_AuditLog_AppUser");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.ToTable("Branch");

            entity.Property(e => e.City).HasMaxLength(80);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Branch_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Branch_IsActive");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Nip)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NumberingPrefix)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Street).HasMaxLength(120);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.ToTable("Brand");

            entity.HasIndex(e => e.Name, "UQ_Brand_Name").IsUnique();

            entity.Property(e => e.CountryOfOrigin).HasMaxLength(60);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Brand_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Brand_IsActive");
            entity.Property(e => e.Name).HasMaxLength(60);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<CalendarEvent>(entity =>
        {
            entity.ToTable("CalendarEvent");

            entity.HasIndex(e => e.AppUserId, "IX_CalendarEvent_AppUserId");

            entity.HasIndex(e => e.CustomerId, "IX_CalendarEvent_CustomerId");

            entity.HasIndex(e => e.StartsAt, "IX_CalendarEvent_StartsAt");

            entity.HasIndex(e => e.VehicleId, "IX_CalendarEvent_VehicleId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CalendarEvent_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.EndsAt).HasPrecision(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_CalendarEvent_IsActive");
            entity.Property(e => e.StartsAt).HasPrecision(0);
            entity.Property(e => e.Status).HasDefaultValue((byte)1, "DF_CalendarEvent_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.AppUser).WithMany(p => p.CalendarEvents)
                .HasForeignKey(d => d.AppUserId)
                .HasConstraintName("FK_CalendarEvent_AppUser");

            entity.HasOne(d => d.Customer).WithMany(p => p.CalendarEvents)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_CalendarEvent_Customer");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.CalendarEvents)
                .HasForeignKey(d => d.VehicleId)
                .HasConstraintName("FK_CalendarEvent_Vehicle");
        });

        modelBuilder.Entity<CashTransaction>(entity =>
        {
            entity.ToTable("CashTransaction");

            entity.HasIndex(e => e.AppUserId, "IX_CashTransaction_AppUserId");

            entity.HasIndex(e => e.BranchId, "IX_CashTransaction_BranchId");

            entity.HasIndex(e => e.Number, "UQ_CashTransaction_Number").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CashTransaction_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_CashTransaction_IsActive");
            entity.Property(e => e.Kind)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.AppUser).WithMany(p => p.CashTransactions)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CashTransaction_AppUser");

            entity.HasOne(d => d.Branch).WithMany(p => p.CashTransactions)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CashTransaction_Branch");
        });

        modelBuilder.Entity<CompanySetting>(entity =>
        {
            entity.ToTable("CompanySetting");

            entity.HasIndex(e => e.SettingKey, "UQ_CompanySetting_SettingKey").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CompanySetting_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_CompanySetting_IsActive");
            entity.Property(e => e.SettingKey)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.ToTable("Complaint");

            entity.HasIndex(e => e.CustomerId, "IX_Complaint_CustomerId");

            entity.HasIndex(e => e.SalesDocumentId, "IX_Complaint_SalesDocumentId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Complaint_CreatedAt");
            entity.Property(e => e.Decision).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.HandlingCost).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Complaint_IsActive");
            entity.Property(e => e.Status).HasDefaultValue((byte)1, "DF_Complaint_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Customer).WithMany(p => p.Complaints)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Complaint_Customer");

            entity.HasOne(d => d.SalesDocument).WithMany(p => p.Complaints)
                .HasForeignKey(d => d.SalesDocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Complaint_SalesDocument");
        });

        modelBuilder.Entity<CostCategory>(entity =>
        {
            entity.ToTable("CostCategory");

            entity.HasIndex(e => e.Name, "UQ_CostCategory_Name").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CostCategory_CreatedAt");
            entity.Property(e => e.IncludedInMargin).HasDefaultValue(true, "DF_CostCategory_IncludedInMargin");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_CostCategory_IsActive");
            entity.Property(e => e.Name).HasMaxLength(60);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.ToTable("Country");

            entity.HasIndex(e => e.IsoCode, "UQ_Country_IsoCode").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Country_CreatedAt");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.DefaultDutyRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.EstimatedTransportCost).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Country_IsActive");
            entity.Property(e => e.IsoCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Name).HasMaxLength(60);
            entity.Property(e => e.TypicalTransport).HasMaxLength(60);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customer");

            entity.HasIndex(e => e.LastName, "IX_Customer_LastName");

            entity.HasIndex(e => e.Nip, "IX_Customer_Nip");

            entity.Property(e => e.City).HasMaxLength(80);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("PL", "DF_Customer_CountryCode");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Customer_CreatedAt");
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Customer_IsActive");
            entity.Property(e => e.LastName).HasMaxLength(80);
            entity.Property(e => e.Nip)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Pesel).HasMaxLength(256);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Street).HasMaxLength(120);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.VatEuNumber)
                .HasMaxLength(14)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CustomerInquiry>(entity =>
        {
            entity.ToTable("CustomerInquiry");

            entity.HasIndex(e => e.CustomerId, "IX_CustomerInquiry_CustomerId");

            entity.Property(e => e.Brand).HasMaxLength(60);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CustomerInquiry_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_CustomerInquiry_IsActive");
            entity.Property(e => e.MaxBudget).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Model).HasMaxLength(80);
            entity.Property(e => e.Status).HasDefaultValue((byte)1, "DF_CustomerInquiry_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerInquiries)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerInquiry_Customer");
        });

        modelBuilder.Entity<FixedCost>(entity =>
        {
            entity.ToTable("FixedCost");

            entity.HasIndex(e => e.BranchId, "IX_FixedCost_BranchId");

            entity.HasIndex(e => e.CostCategoryId, "IX_FixedCost_CostCategoryId");

            entity.Property(e => e.AllocationMethod).HasDefaultValue((byte)1, "DF_FixedCost_AllocationMethod");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_FixedCost_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_FixedCost_IsActive");
            entity.Property(e => e.MonthlyAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Branch).WithMany(p => p.FixedCosts)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FixedCost_Branch");

            entity.HasOne(d => d.CostCategory).WithMany(p => p.FixedCosts)
                .HasForeignKey(d => d.CostCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FixedCost_CostCategory");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("Location");

            entity.HasIndex(e => e.BranchId, "IX_Location_BranchId");

            entity.Property(e => e.City).HasMaxLength(80);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Location_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Location_IsActive");
            entity.Property(e => e.Name).HasMaxLength(80);
            entity.Property(e => e.Street).HasMaxLength(120);
            entity.Property(e => e.Type).HasDefaultValue((byte)1, "DF_Location_Type");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Branch).WithMany(p => p.Locations)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_Location_Branch");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notification");

            entity.HasIndex(e => e.AppUserId, "IX_Notification_AppUserId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Notification_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Notification_IsActive");
            entity.Property(e => e.Link).HasMaxLength(200);
            entity.Property(e => e.Message).HasMaxLength(500);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.AppUser).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notification_AppUser");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payment");

            entity.HasIndex(e => e.SettlementId, "IX_Payment_SettlementId");

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Payment_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Payment_IsActive");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Settlement).WithMany(p => p.Payments)
                .HasForeignKey(d => d.SettlementId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Settlement");
        });

        modelBuilder.Entity<PriceHistory>(entity =>
        {
            entity.ToTable("PriceHistory");

            entity.HasIndex(e => e.ChangedById, "IX_PriceHistory_ChangedById");

            entity.HasIndex(e => e.VehicleId, "IX_PriceHistory_VehicleId");

            entity.Property(e => e.ChangedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PriceHistory_ChangedAt");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PriceHistory_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_PriceHistory_IsActive");
            entity.Property(e => e.NewPrice).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.OldPrice).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Reason).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.ChangedBy).WithMany(p => p.PriceHistories)
                .HasForeignKey(d => d.ChangedById)
                .HasConstraintName("FK_PriceHistory_AppUser_ChangedBy");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.PriceHistories)
                .HasForeignKey(d => d.VehicleId)
                .HasConstraintName("FK_PriceHistory_Vehicle");
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.ToTable("Purchase");

            entity.HasIndex(e => e.CountryId, "IX_Purchase_CountryId");

            entity.HasIndex(e => e.PurchaseDate, "IX_Purchase_PurchaseDate");

            entity.HasIndex(e => e.PurchaseSourceId, "IX_Purchase_PurchaseSourceId");

            entity.HasIndex(e => e.SellerId, "IX_Purchase_SellerId");

            entity.HasIndex(e => e.TaxScenarioId, "IX_Purchase_TaxScenarioId");

            entity.HasIndex(e => e.VehicleId, "IX_Purchase_VehicleId");

            entity.HasIndex(e => e.Number, "UQ_Purchase_Number").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Purchase_CreatedAt");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CustomsDuty).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Excise).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ImportVat).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.InputVat).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Purchase_IsActive");
            entity.Property(e => e.NbpRate)
                .HasDefaultValue(1m, "DF_Purchase_NbpRate")
                .HasColumnType("decimal(12, 6)");
            entity.Property(e => e.NbpTableNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Pcc).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PriceInCurrency).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PricePln).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.SellerDocumentNumber).HasMaxLength(60);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Country).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Purchase_Country");

            entity.HasOne(d => d.PurchaseSource).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.PurchaseSourceId)
                .HasConstraintName("FK_Purchase_PurchaseSource");

            entity.HasOne(d => d.Seller).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.SellerId)
                .HasConstraintName("FK_Purchase_Customer_Seller");

            entity.HasOne(d => d.TaxScenario).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.TaxScenarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Purchase_TaxScenario");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Purchase_Vehicle");
        });

        modelBuilder.Entity<PurchaseSource>(entity =>
        {
            entity.ToTable("PurchaseSource");

            entity.HasIndex(e => e.Name, "UQ_PurchaseSource_Name").IsUnique();

            entity.Property(e => e.CommissionPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PurchaseSource_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_PurchaseSource_IsActive");
            entity.Property(e => e.Name).HasMaxLength(80);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.Website).HasMaxLength(200);
        });

        modelBuilder.Entity<RegistrationStep>(entity =>
        {
            entity.ToTable("RegistrationStep");

            entity.HasIndex(e => e.VehicleId, "IX_RegistrationStep_VehicleId");

            entity.Property(e => e.Cost).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_RegistrationStep_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_RegistrationStep_IsActive");
            entity.Property(e => e.Notes).HasMaxLength(300);
            entity.Property(e => e.Status).HasDefaultValue((byte)1, "DF_RegistrationStep_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Vehicle).WithMany(p => p.RegistrationSteps)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RegistrationStep_Vehicle");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservation");

            entity.HasIndex(e => e.CustomerId, "IX_Reservation_CustomerId");

            entity.HasIndex(e => e.VehicleId, "IX_Reservation_VehicleId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Reservation_CreatedAt");
            entity.Property(e => e.Deposit).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Reservation_IsActive");
            entity.Property(e => e.IsRefundable).HasDefaultValue(true, "DF_Reservation_IsRefundable");
            entity.Property(e => e.Status).HasDefaultValue((byte)1, "DF_Reservation_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Customer).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservation_Customer");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservation_Vehicle");
        });

        modelBuilder.Entity<SalesDocument>(entity =>
        {
            entity.ToTable("SalesDocument");

            entity.HasIndex(e => e.BuyerId, "IX_SalesDocument_BuyerId");

            entity.HasIndex(e => e.SaleDate, "IX_SalesDocument_SaleDate");

            entity.HasIndex(e => e.TaxScenarioId, "IX_SalesDocument_TaxScenarioId");

            entity.HasIndex(e => e.VehicleId, "IX_SalesDocument_VehicleId");

            entity.HasIndex(e => e.Number, "UQ_SalesDocument_Number").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SalesDocument_CreatedAt");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("PLN", "DF_SalesDocument_CurrencyCode");
            entity.Property(e => e.GrossPrice).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_SalesDocument_IsActive");
            entity.Property(e => e.KsefNumber)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.KsefSentAt).HasPrecision(0);
            entity.Property(e => e.Margin).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.NbpRate).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.NetAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.VatAmount).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Buyer).WithMany(p => p.SalesDocuments)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesDocument_Customer_Buyer");

            entity.HasOne(d => d.TaxScenario).WithMany(p => p.SalesDocuments)
                .HasForeignKey(d => d.TaxScenarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesDocument_TaxScenario");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.SalesDocuments)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesDocument_Vehicle");
        });

        modelBuilder.Entity<SalesTarget>(entity =>
        {
            entity.ToTable("SalesTarget");

            entity.HasIndex(e => e.BranchId, "IX_SalesTarget_BranchId");

            entity.HasIndex(e => new { e.BranchId, e.TargetYear, e.TargetMonth }, "UQ_SalesTarget_BranchId_TargetYear_TargetMonth").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SalesTarget_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_SalesTarget_IsActive");
            entity.Property(e => e.TargetProfit).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Branch).WithMany(p => p.SalesTargets)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesTarget_Branch");
        });

        modelBuilder.Entity<ServiceProvider>(entity =>
        {
            entity.ToTable("ServiceProvider");

            entity.Property(e => e.City).HasMaxLength(80);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ServiceProvider_CreatedAt");
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ServiceProvider_IsActive");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Nip)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
        });

        modelBuilder.Entity<ServiceTask>(entity =>
        {
            entity.ToTable("ServiceTask");

            entity.HasIndex(e => e.ServiceProviderId, "IX_ServiceTask_ServiceProviderId");

            entity.HasIndex(e => e.VehicleId, "IX_ServiceTask_VehicleId");

            entity.Property(e => e.ActualCost).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ServiceTask_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ServiceTask_IsActive");
            entity.Property(e => e.PlannedCost).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Priority).HasDefaultValue((byte)2, "DF_ServiceTask_Priority");
            entity.Property(e => e.Status).HasDefaultValue((byte)1, "DF_ServiceTask_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.ServiceProvider).WithMany(p => p.ServiceTasks)
                .HasForeignKey(d => d.ServiceProviderId)
                .HasConstraintName("FK_ServiceTask_ServiceProvider");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.ServiceTasks)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ServiceTask_Vehicle");
        });

        modelBuilder.Entity<Settlement>(entity =>
        {
            entity.ToTable("Settlement");

            entity.HasIndex(e => e.CustomerId, "IX_Settlement_CustomerId");

            entity.HasIndex(e => e.DueDate, "IX_Settlement_DueDate");

            entity.HasIndex(e => e.ServiceProviderId, "IX_Settlement_ServiceProviderId");

            entity.HasIndex(e => e.VehicleId, "IX_Settlement_VehicleId");

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Settlement_CreatedAt");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("PLN", "DF_Settlement_CurrencyCode");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Settlement_IsActive");
            entity.Property(e => e.SourceDocument).HasMaxLength(60);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Customer).WithMany(p => p.Settlements)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Settlement_Customer");

            entity.HasOne(d => d.ServiceProvider).WithMany(p => p.Settlements)
                .HasForeignKey(d => d.ServiceProviderId)
                .HasConstraintName("FK_Settlement_ServiceProvider");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Settlements)
                .HasForeignKey(d => d.VehicleId)
                .HasConstraintName("FK_Settlement_Vehicle");
        });

        modelBuilder.Entity<TaxScenario>(entity =>
        {
            entity.ToTable("TaxScenario");

            entity.HasIndex(e => e.Code, "UQ_TaxScenario_Code").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_TaxScenario_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_TaxScenario_IsActive");
            entity.Property(e => e.Name).HasMaxLength(120);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.VatRate).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<TradeIn>(entity =>
        {
            entity.ToTable("TradeIn");

            entity.HasIndex(e => e.PurchaseId, "IX_TradeIn_PurchaseId");

            entity.HasIndex(e => e.SalesDocumentId, "IX_TradeIn_SalesDocumentId");

            entity.Property(e => e.AdditionalPayment).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_TradeIn_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_TradeIn_IsActive");
            entity.Property(e => e.TradeInValue).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Purchase).WithMany(p => p.TradeIns)
                .HasForeignKey(d => d.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TradeIn_Purchase");

            entity.HasOne(d => d.SalesDocument).WithMany(p => p.TradeIns)
                .HasForeignKey(d => d.SalesDocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TradeIn_SalesDocument");
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("Vehicle");

            entity.HasIndex(e => e.LocationId, "IX_Vehicle_LocationId");

            entity.HasIndex(e => e.OwnerId, "IX_Vehicle_OwnerId");

            entity.HasIndex(e => new { e.Status, e.IntakeDate }, "IX_Vehicle_Status_IntakeDate");

            entity.HasIndex(e => e.VehicleModelId, "IX_Vehicle_VehicleModelId");

            entity.HasIndex(e => e.Vin, "UQ_Vehicle_Vin")
                .IsUnique()
                .HasFilter("([IsActive]=(1))");

            entity.Property(e => e.Color).HasMaxLength(40);
            entity.Property(e => e.ConsignmentFee).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Vehicle_CreatedAt");
            entity.Property(e => e.DamageHistory).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Vehicle_IsActive");
            entity.Property(e => e.KeyCount).HasDefaultValue((byte)2, "DF_Vehicle_KeyCount");
            entity.Property(e => e.ListPrice).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.MarketPricePln).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.MinimumPrice).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.OwnerPayoutAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PreparationBudget).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Status).HasDefaultValue((byte)1, "DF_Vehicle_Status");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.Location).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_Vehicle_Location");

            entity.HasOne(d => d.Owner).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.OwnerId)
                .HasConstraintName("FK_Vehicle_Customer_Owner");

            entity.HasOne(d => d.VehicleModel).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.VehicleModelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicle_VehicleModel");
        });

        modelBuilder.Entity<VehicleCost>(entity =>
        {
            entity.ToTable("VehicleCost");

            entity.HasIndex(e => e.CostCategoryId, "IX_VehicleCost_CostCategoryId");

            entity.HasIndex(e => e.ServiceProviderId, "IX_VehicleCost_ServiceProviderId");

            entity.HasIndex(e => e.ServiceTaskId, "IX_VehicleCost_ServiceTaskId");

            entity.HasIndex(e => e.VehicleId, "IX_VehicleCost_VehicleId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_VehicleCost_CreatedAt");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("PLN", "DF_VehicleCost_CurrencyCode");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.DocumentImagePath).HasMaxLength(400);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_VehicleCost_IsActive");
            entity.Property(e => e.NbpRate).HasColumnType("decimal(12, 6)");
            entity.Property(e => e.NetAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1m, "DF_VehicleCost_Quantity")
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.VatAmount).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.CostCategory).WithMany(p => p.VehicleCosts)
                .HasForeignKey(d => d.CostCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCost_CostCategory");

            entity.HasOne(d => d.ServiceProvider).WithMany(p => p.VehicleCosts)
                .HasForeignKey(d => d.ServiceProviderId)
                .HasConstraintName("FK_VehicleCost_ServiceProvider");

            entity.HasOne(d => d.ServiceTask).WithMany(p => p.VehicleCosts)
                .HasForeignKey(d => d.ServiceTaskId)
                .HasConstraintName("FK_VehicleCost_ServiceTask");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleCosts)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCost_Vehicle");
        });

        modelBuilder.Entity<VehicleModel>(entity =>
        {
            entity.ToTable("VehicleModel");

            entity.HasIndex(e => e.BrandId, "IX_VehicleModel_BrandId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_VehicleModel_CreatedAt");
            entity.Property(e => e.Generation).HasMaxLength(40);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_VehicleModel_IsActive");
            entity.Property(e => e.Name).HasMaxLength(80);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Brand).WithMany(p => p.VehicleModels)
                .HasForeignKey(d => d.BrandId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModel_Brand");
        });

        modelBuilder.Entity<VehiclePhoto>(entity =>
        {
            entity.ToTable("VehiclePhoto");

            entity.HasIndex(e => e.VehicleId, "IX_VehiclePhoto_VehicleId");

            entity.Property(e => e.Caption).HasMaxLength(200);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_VehiclePhoto_CreatedAt");
            entity.Property(e => e.FilePath).HasMaxLength(400);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_VehiclePhoto_IsActive");
            entity.Property(e => e.ThumbnailPath).HasMaxLength(400);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehiclePhotos)
                .HasForeignKey(d => d.VehicleId)
                .HasConstraintName("FK_VehiclePhoto_Vehicle");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
