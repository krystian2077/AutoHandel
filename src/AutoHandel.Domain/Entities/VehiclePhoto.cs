using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class VehiclePhoto
{
    public int VehiclePhotoId { get; set; }

    public int VehicleId { get; set; }

    public string FilePath { get; set; } = null!;

    public string? ThumbnailPath { get; set; }

    public short SortOrder { get; set; }

    public bool IsMain { get; set; }

    public bool IsDamage { get; set; }

    public string? Caption { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
}
