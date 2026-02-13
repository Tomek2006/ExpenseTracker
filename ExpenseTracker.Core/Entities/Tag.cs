using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Tag
{
    public int TagId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();

    public virtual User User { get; set; } = null!;
}
