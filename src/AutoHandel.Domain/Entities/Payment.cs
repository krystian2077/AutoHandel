using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int SettlementId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public byte Method { get; set; }

    public bool IsDeposit { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Settlement Settlement { get; set; } = null!;
}
