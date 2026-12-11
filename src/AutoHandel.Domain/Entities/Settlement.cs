using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Settlement
{
    public int SettlementId { get; set; }

    public int? CustomerId { get; set; }

    public int? ServiceProviderId { get; set; }

    public int? VehicleId { get; set; }

    public byte Direction { get; set; }

    public decimal Amount { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public DateOnly DueDate { get; set; }

    public string? SourceDocument { get; set; }

    public bool IsSettled { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ServiceProvider? ServiceProvider { get; set; }

    public virtual Vehicle? Vehicle { get; set; }
}
