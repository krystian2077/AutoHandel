using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Country
{
    public int CountryId { get; set; }

    public string Name { get; set; } = null!;

    public string IsoCode { get; set; } = null!;

    public byte Zone { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public decimal DefaultDutyRate { get; set; }

    public bool HasPreferentialAgreement { get; set; }

    public bool IsLeftHandTraffic { get; set; }

    public string? TypicalTransport { get; set; }

    public decimal? EstimatedTransportCost { get; set; }

    public short? DeliveryDays { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
