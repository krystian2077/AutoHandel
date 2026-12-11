using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class SalesTarget
{
    public int SalesTargetId { get; set; }

    public int BranchId { get; set; }

    public short TargetYear { get; set; }

    public byte TargetMonth { get; set; }

    public short VehicleCount { get; set; }

    public decimal TargetProfit { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Branch Branch { get; set; } = null!;
}
