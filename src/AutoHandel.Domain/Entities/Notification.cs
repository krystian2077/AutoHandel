using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Notification
{
    public int NotificationId { get; set; }

    public int AppUserId { get; set; }

    public byte Type { get; set; }

    public string Message { get; set; } = null!;

    public string? Link { get; set; }

    public bool IsRead { get; set; }

    public bool IsEmailed { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;
}
