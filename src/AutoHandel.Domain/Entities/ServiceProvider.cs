using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class ServiceProvider
{
    public int ServiceProviderId { get; set; }

    public string Name { get; set; } = null!;

    public byte Specialization { get; set; }

    public string? Nip { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? City { get; set; }

    public byte? Rating { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ServiceTask> ServiceTasks { get; set; } = new List<ServiceTask>();

    public virtual ICollection<Settlement> Settlements { get; set; } = new List<Settlement>();

    public virtual ICollection<VehicleCost> VehicleCosts { get; set; } = new List<VehicleCost>();
}
