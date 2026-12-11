using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class PurchaseSource
{
    public int PurchaseSourceId { get; set; }

    public string Name { get; set; } = null!;

    public byte Type { get; set; }

    public decimal? CommissionPercent { get; set; }

    public string? Website { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
