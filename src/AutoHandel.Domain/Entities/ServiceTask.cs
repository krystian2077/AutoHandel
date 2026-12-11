using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class ServiceTask
{
    public int ServiceTaskId { get; set; }

    public int VehicleId { get; set; }

    public int? ServiceProviderId { get; set; }

    public string Description { get; set; } = null!;

    public byte Type { get; set; }

    public byte Priority { get; set; }

    public byte Status { get; set; }

    public decimal? PlannedCost { get; set; }

    public decimal? ActualCost { get; set; }

    public DateOnly? PlannedDate { get; set; }

    public DateOnly? CompletedDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ServiceProvider? ServiceProvider { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;

    public virtual ICollection<VehicleCost> VehicleCosts { get; set; } = new List<VehicleCost>();
}
