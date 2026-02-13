using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Merchant
{
    public int MerchantId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}
