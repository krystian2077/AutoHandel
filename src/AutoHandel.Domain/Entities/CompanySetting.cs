using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class CompanySetting
{
    public int CompanySettingId { get; set; }

    public string SettingKey { get; set; } = null!;

    public string? SettingValue { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
