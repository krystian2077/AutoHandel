using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class CustomerInquiry
{
    public int CustomerInquiryId { get; set; }

    public int CustomerId { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public short? YearFrom { get; set; }

    public decimal? MaxBudget { get; set; }

    public int? MaxMileage { get; set; }

    public byte? Powertrain { get; set; }

    public byte Status { get; set; }

    public DateOnly InquiryDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;
}
