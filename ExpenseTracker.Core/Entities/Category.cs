using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Category
{
    public int CategoryId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string Icon { get; set; } = null!;

    public bool IsArchived { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<CategoryRule> CategoryRules { get; set; } = new List<CategoryRule>();

    public virtual ICollection<MonthlyBudget> MonthlyBudgets { get; set; } = new List<MonthlyBudget>();

    public virtual ICollection<TransactionSplit> TransactionSplits { get; set; } = new List<TransactionSplit>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}
