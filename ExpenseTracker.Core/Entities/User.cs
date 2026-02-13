using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string Email { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public byte[]? PasswordHash { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();

    public virtual ICollection<CategoryRule> CategoryRules { get; set; } = new List<CategoryRule>();

    public virtual ICollection<ImportTransactionStaging> ImportTransactionStagings { get; set; } = new List<ImportTransactionStaging>();

    public virtual ICollection<Merchant> Merchants { get; set; } = new List<Merchant>();

    public virtual ICollection<MonthlyBudget> MonthlyBudgets { get; set; } = new List<MonthlyBudget>();

    public virtual ICollection<Reconciliation> Reconciliations { get; set; } = new List<Reconciliation>();

    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();

    public virtual ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual UserPreference? UserPreference { get; set; }
}
