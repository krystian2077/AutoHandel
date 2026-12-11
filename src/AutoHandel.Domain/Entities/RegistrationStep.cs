using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class RegistrationStep
{
    public int RegistrationStepId { get; set; }

    public int VehicleId { get; set; }

    public byte Step { get; set; }

    public byte Status { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateOnly? CompletedDate { get; set; }

    public decimal? Cost { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
