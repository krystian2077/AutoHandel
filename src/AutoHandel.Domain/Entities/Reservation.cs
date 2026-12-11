using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Reservation
{
    public int ReservationId { get; set; }

    public int VehicleId { get; set; }

    public int CustomerId { get; set; }

    public DateOnly DateFrom { get; set; }

    public DateOnly DateTo { get; set; }

    public decimal Deposit { get; set; }

    public bool IsRefundable { get; set; }

    public byte Status { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
