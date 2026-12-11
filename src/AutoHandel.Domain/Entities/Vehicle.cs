using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Vehicle
{
    public int VehicleId { get; set; }

    public int VehicleModelId { get; set; }

    public int? LocationId { get; set; }

    public int? OwnerId { get; set; }

    public string Vin { get; set; } = null!;

    public short ModelYear { get; set; }

    public int Mileage { get; set; }

    public int? EngineCapacityCm3 { get; set; }

    public byte Powertrain { get; set; }

    public short? PowerHp { get; set; }

    public string? Color { get; set; }

    public string? Equipment { get; set; }

    public string? Description { get; set; }

    public byte KeyCount { get; set; }

    public bool IsNew { get; set; }

    public bool IsRegisteredInPoland { get; set; }

    public byte Status { get; set; }

    public decimal? MarketPricePln { get; set; }

    public decimal? ListPrice { get; set; }

    public decimal? MinimumPrice { get; set; }

    public decimal? PreparationBudget { get; set; }

    public bool? IsMileageVerified { get; set; }

    public string? DamageHistory { get; set; }

    public DateOnly? IntakeDate { get; set; }

    public DateOnly? EntryToPolandDate { get; set; }

    public bool IsConsignment { get; set; }

    public decimal? OwnerPayoutAmount { get; set; }

    public decimal? ConsignmentFee { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

    public virtual ICollection<CalendarEvent> CalendarEvents { get; set; } = new List<CalendarEvent>();

    public virtual Location? Location { get; set; }

    public virtual Customer? Owner { get; set; }

    public virtual ICollection<PriceHistory> PriceHistories { get; set; } = new List<PriceHistory>();

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    public virtual ICollection<RegistrationStep> RegistrationSteps { get; set; } = new List<RegistrationStep>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual ICollection<SalesDocument> SalesDocuments { get; set; } = new List<SalesDocument>();

    public virtual ICollection<ServiceTask> ServiceTasks { get; set; } = new List<ServiceTask>();

    public virtual ICollection<Settlement> Settlements { get; set; } = new List<Settlement>();

    public virtual ICollection<VehicleCost> VehicleCosts { get; set; } = new List<VehicleCost>();

    public virtual VehicleModel VehicleModel { get; set; } = null!;

    public virtual ICollection<VehiclePhoto> VehiclePhotos { get; set; } = new List<VehiclePhoto>();
}
