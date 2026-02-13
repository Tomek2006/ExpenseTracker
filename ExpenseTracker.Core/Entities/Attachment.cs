using System;
using System.Collections.Generic;

namespace ExpenseTracker.Core.Entities;

public partial class Attachment
{
    public int AttachmentId { get; set; }

    public long TransactionId { get; set; }

    public int UploadedByUserId { get; set; }

    public string FileName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public DateTime UploadedAtUtc { get; set; }

    public virtual Transaction Transaction { get; set; } = null!;

    public virtual User UploadedByUser { get; set; } = null!;
}
