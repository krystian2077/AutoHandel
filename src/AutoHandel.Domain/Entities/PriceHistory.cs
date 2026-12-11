using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class PriceHistory
{
    public int PriceHistoryId { get; set; }

    public int VehicleId { get; set; }

    public DateTime ChangedAt { get; set; }

    public decimal? OldPrice { get; set; }

    public decimal NewPrice { get; set; }

    public string? Reason { get; set; }

    public int? ChangedById { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual AppUser? ChangedBy { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
