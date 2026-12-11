using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Complaint
{
    public int ComplaintId { get; set; }

    public int SalesDocumentId { get; set; }

    public int CustomerId { get; set; }

    public DateOnly ReportedDate { get; set; }

    public string Description { get; set; } = null!;

    public byte Basis { get; set; }

    public byte Status { get; set; }

    public decimal? HandlingCost { get; set; }

    public string? Decision { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual SalesDocument SalesDocument { get; set; } = null!;
}
