using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class TransactionTag
{
    public long TransactionTagId { get; set; }

    public int UserId { get; set; }

    public long TransactionId { get; set; }

    public int TagId { get; set; }

    public virtual Tag Tag { get; set; } = null!;

    public virtual Transaction Transaction { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
