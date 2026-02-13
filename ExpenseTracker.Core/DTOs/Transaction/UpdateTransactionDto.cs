namespace ExpenseTracker.Core.DTOs.Transaction
{
    public class UpdateTransactionDto
    {
        public int AccountId { get; set; }
        public int? CategoryId { get; set; }
        public int? MerchantId { get; set; }
        public DateOnly OccurredAt { get; set; }
        public decimal Amount { get; set; }
        public string? Memo { get; set; }
        public string Type { get; set; } = null!;
        public bool IsPending { get; set; }
        public List<int> TagIds { get; set; } = new();
    }
}
