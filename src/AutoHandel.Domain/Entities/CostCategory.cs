using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class CostCategory
{
    public int CostCategoryId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsTax { get; set; }

    public bool IncludedInMargin { get; set; }

    public short SortOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<FixedCost> FixedCosts { get; set; } = new List<FixedCost>();

    public virtual ICollection<VehicleCost> VehicleCosts { get; set; } = new List<VehicleCost>();
}
