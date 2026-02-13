using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Transaction
{
    public long TransactionId { get; set; }

    public int UserId { get; set; }

    public int AccountId { get; set; }

    public int? CategoryId { get; set; }

    public int? MerchantId { get; set; }

    public DateOnly OccurredAt { get; set; }

    public DateTime BookedAtUtc { get; set; }

    public decimal Amount { get; set; }

    public string? Memo { get; set; }

    public string Type { get; set; } = null!;

    public Guid? TransferGroupId { get; set; }

    public string? ExternalRef { get; set; }

    public bool IsPending { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

    public virtual Category? Category { get; set; }

    public virtual Merchant? Merchant { get; set; }

    public virtual Reconciliation? Reconciliation { get; set; }

    public virtual ICollection<TransactionSplit> TransactionSplits { get; set; } = new List<TransactionSplit>();

    public virtual ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();

    public virtual User User { get; set; } = null!;
}
