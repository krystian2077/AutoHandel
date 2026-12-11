using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class TaxScenario
{
    public int TaxScenarioId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public byte Kind { get; set; }

    public bool HasCustomsDuty { get; set; }

    public bool HasExcise { get; set; }

    public bool HasPcc { get; set; }

    public bool HasImportVat { get; set; }

    public bool IsVatDeductible { get; set; }

    public decimal? VatRate { get; set; }

    public bool IsMarginScheme { get; set; }

    public bool RequiresVatEu { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    public virtual ICollection<SalesDocument> SalesDocuments { get; set; } = new List<SalesDocument>();
}
