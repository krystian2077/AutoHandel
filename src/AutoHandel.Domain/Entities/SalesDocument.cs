using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class SalesDocument
{
    public int SalesDocumentId { get; set; }

    public int VehicleId { get; set; }

    public int BuyerId { get; set; }

    public int TaxScenarioId { get; set; }

    public string Number { get; set; } = null!;

    public byte Kind { get; set; }

    public DateOnly SaleDate { get; set; }

    public decimal GrossPrice { get; set; }

    public decimal NetAmount { get; set; }

    public decimal VatAmount { get; set; }

    public decimal? Margin { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public decimal? NbpRate { get; set; }

    public byte PaymentMethod { get; set; }

    public DateOnly? PaymentDueDate { get; set; }

    public bool IsPaid { get; set; }

    public byte KsefStatus { get; set; }

    public string? KsefNumber { get; set; }

    public DateTime? KsefSentAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Customer Buyer { get; set; } = null!;

    public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();

    public virtual TaxScenario TaxScenario { get; set; } = null!;

    public virtual ICollection<TradeIn> TradeIns { get; set; } = new List<TradeIn>();

    public virtual Vehicle Vehicle { get; set; } = null!;
}
