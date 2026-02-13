using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class UserPreference
{
    public int UserId { get; set; }

    public string BaseCurrencyCode { get; set; } = null!;

    public string WeekStart { get; set; } = null!;

    public string TimeZone { get; set; } = null!;

    public int? DefaultAccountId { get; set; }

    public string Theme { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public virtual Currency BaseCurrencyCodeNavigation { get; set; } = null!;

    public virtual Account? DefaultAccount { get; set; }

    public virtual User User { get; set; } = null!;
}
