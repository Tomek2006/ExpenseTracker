using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Currency
{
    public string CurrencyCode { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Symbol { get; set; }

    public byte Decimals { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual ICollection<UserPreference> UserPreferences { get; set; } = new List<UserPreference>();
}
