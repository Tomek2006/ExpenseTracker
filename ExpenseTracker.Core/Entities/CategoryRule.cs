using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class CategoryRule
{
    public int RuleId { get; set; }

    public int UserId { get; set; }

    public int CategoryId { get; set; }

    public string Pattern { get; set; } = null!;

    public string MatchField { get; set; } = null!;

    public string MatchType { get; set; } = null!;

    public int Priority { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
