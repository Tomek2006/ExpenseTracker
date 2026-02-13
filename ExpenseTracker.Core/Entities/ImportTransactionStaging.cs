using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class ImportTransactionStaging
{
    public long StagingId { get; set; }

    public int UserId { get; set; }

    public string? Source { get; set; }

    public string? ExternalRef { get; set; }

    public string RawDate { get; set; } = null!;

    public string RawAmount { get; set; } = null!;

    public string? RawMemo { get; set; }

    public string? RawMerchant { get; set; }

    public DateTime LoadedAtUtc { get; set; }

    public virtual User User { get; set; } = null!;
}
