using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class VehicleCost
{
    public int VehicleCostId { get; set; }

    public int VehicleId { get; set; }

    public int CostCategoryId { get; set; }

    public int? ServiceProviderId { get; set; }

    public int? ServiceTaskId { get; set; }

    public DateOnly CostDate { get; set; }

    public byte Type { get; set; }

    public decimal Quantity { get; set; }

    public decimal NetAmount { get; set; }

    public decimal VatAmount { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public decimal? NbpRate { get; set; }

    public bool HasVatInvoice { get; set; }

    public bool IsVatDeductible { get; set; }

    public bool IsPlanned { get; set; }

    public string? Description { get; set; }

    public string? DocumentImagePath { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual CostCategory CostCategory { get; set; } = null!;

    public virtual ServiceProvider? ServiceProvider { get; set; }

    public virtual ServiceTask? ServiceTask { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
