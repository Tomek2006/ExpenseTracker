using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class MonthlyBudget
{
    public int BudgetId { get; set; }

    public int UserId { get; set; }

    public int CategoryId { get; set; }

    public string YearMonth { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
