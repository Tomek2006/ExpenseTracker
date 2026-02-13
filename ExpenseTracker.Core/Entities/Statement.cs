using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Statement
{
    public int StatementId { get; set; }

    public int AccountId { get; set; }

    public DateOnly PeriodStart { get; set; }

    public DateOnly PeriodEnd { get; set; }

    public decimal OpeningBalance { get; set; }

    public decimal ClosingBalance { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<Reconciliation> Reconciliations { get; set; } = new List<Reconciliation>();
}
