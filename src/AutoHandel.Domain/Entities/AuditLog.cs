using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class AuditLog
{
    public long AuditLogId { get; set; }

    public int? AppUserId { get; set; }

    public DateTime OccurredAt { get; set; }

    public string TableName { get; set; } = null!;

    public string RecordId { get; set; } = null!;

    public string Operation { get; set; } = null!;

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public Guid? CorrelationId { get; set; }

    public virtual AppUser? AppUser { get; set; }
}
