using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class FixedCost
{
    public int FixedCostId { get; set; }

    public int BranchId { get; set; }

    public int CostCategoryId { get; set; }

    public string Name { get; set; } = null!;

    public decimal MonthlyAmount { get; set; }

    public byte AllocationMethod { get; set; }

    public DateOnly ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual CostCategory CostCategory { get; set; } = null!;
}
