using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Account
{
    public int AccountId { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string CurrencyCode { get; set; } = null!;

    public decimal OpeningBalance { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual Currency CurrencyCodeNavigation { get; set; } = null!;

    public virtual ICollection<Statement> Statements { get; set; } = new List<Statement>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserPreference> UserPreferences { get; set; } = new List<UserPreference>();
}
