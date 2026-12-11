using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Location
{
    public int LocationId { get; set; }

    public int? BranchId { get; set; }

    public string Name { get; set; } = null!;

    public byte Type { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public short? Capacity { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
