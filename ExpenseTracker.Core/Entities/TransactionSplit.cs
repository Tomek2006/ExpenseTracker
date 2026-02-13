using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class TransactionSplit
{
    public long SplitId { get; set; }

    public long TransactionId { get; set; }

    public int CategoryId { get; set; }

    public decimal Amount { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Transaction Transaction { get; set; } = null!;
}
