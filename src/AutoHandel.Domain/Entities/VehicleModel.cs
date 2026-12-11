using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class VehicleModel
{
    public int VehicleModelId { get; set; }

    public int BrandId { get; set; }

    public string Name { get; set; } = null!;

    public string? Generation { get; set; }

    public byte? BodyType { get; set; }

    public short? YearFrom { get; set; }

    public short? YearTo { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
