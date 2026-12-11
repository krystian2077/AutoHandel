using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Attachment
{
    public int AttachmentId { get; set; }

    public int VehicleId { get; set; }

    public byte Type { get; set; }

    public string FilePath { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public long? SizeBytes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
