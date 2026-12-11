using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class CalendarEvent
{
    public int CalendarEventId { get; set; }

    public int? VehicleId { get; set; }

    public int? CustomerId { get; set; }

    public int? AppUserId { get; set; }

    public byte Type { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public string? Description { get; set; }

    public byte Status { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual AppUser? AppUser { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Vehicle? Vehicle { get; set; }
}
