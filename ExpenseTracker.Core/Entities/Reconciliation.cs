using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Reconciliation
{
    public long TransactionId { get; set; }

    public int StatementId { get; set; }

    public int ClearedByUserId { get; set; }

    public DateTime ClearedAtUtc { get; set; }

    public bool IsCleared { get; set; }

    public string? Notes { get; set; }

    public virtual User ClearedByUser { get; set; } = null!;

    public virtual Statement Statement { get; set; } = null!;

    public virtual Transaction Transaction { get; set; } = null!;
}
