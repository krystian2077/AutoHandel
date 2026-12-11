using System;
using System.Collections.Generic;

namespace AutoHandel.Domain.Entities;

public partial class CashTransaction
{
    public int CashTransactionId { get; set; }

    public int BranchId { get; set; }

    public int AppUserId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public string Kind { get; set; } = null!;

    public string Number { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Title { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual AppUser AppUser { get; set; } = null!;

    public virtual Branch Branch { get; set; } = null!;
}
