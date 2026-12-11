using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class TradeIn
{
    public int TradeInId { get; set; }

    public int SalesDocumentId { get; set; }

    public int PurchaseId { get; set; }

    public decimal TradeInValue { get; set; }

    public decimal AdditionalPayment { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Purchase Purchase { get; set; } = null!;

    public virtual SalesDocument SalesDocument { get; set; } = null!;
}
