using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class Branch
{
    public int BranchId { get; set; }

    public string Name { get; set; } = null!;

    public string? Nip { get; set; }

    public string? Street { get; set; }

    public string? City { get; set; }

    public string? PostalCode { get; set; }

    public string? NumberingPrefix { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AppUser> AppUsers { get; set; } = new List<AppUser>();

    public virtual ICollection<CashTransaction> CashTransactions { get; set; } = new List<CashTransaction>();

    public virtual ICollection<FixedCost> FixedCosts { get; set; } = new List<FixedCost>();

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();

    public virtual ICollection<SalesTarget> SalesTargets { get; set; } = new List<SalesTarget>();
}
