using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Purchase
{
    public int PurchaseId { get; set; }

    public int VehicleId { get; set; }

    public int? SellerId { get; set; }

    public int? PurchaseSourceId { get; set; }

    public int CountryId { get; set; }

    public int TaxScenarioId { get; set; }

    public string Number { get; set; } = null!;

    public DateOnly PurchaseDate { get; set; }

    public string? SellerDocumentNumber { get; set; }

    public decimal PriceInCurrency { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public decimal NbpRate { get; set; }

    public DateOnly RateDate { get; set; }

    public string? NbpTableNumber { get; set; }

    public decimal PricePln { get; set; }

    public decimal InputVat { get; set; }

    public decimal CustomsDuty { get; set; }

    public decimal Excise { get; set; }

    public decimal Pcc { get; set; }

    public decimal ImportVat { get; set; }

    public bool HasProofOfOrigin { get; set; }

    public DateOnly? ExciseDeadline { get; set; }

    public DateOnly? RegistrationDeadline { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Country Country { get; set; } = null!;

    public virtual PurchaseSource? PurchaseSource { get; set; }

    public virtual Customer? Seller { get; set; }

    public virtual TaxScenario TaxScenario { get; set; } = null!;

    public virtual ICollection<TradeIn> TradeIns { get; set; } = new List<TradeIn>();

    public virtual Vehicle Vehicle { get; set; } = null!;
}
