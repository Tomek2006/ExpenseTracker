namespace ExpenseTracker.Core.DTOs.Transaction
{
    public class TransactionDto
    {
        public long TransactionId { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; } = null!;
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? MerchantId { get; set; }
        public string? MerchantName { get; set; }
        public DateOnly OccurredAt { get; set; }
        public decimal Amount { get; set; }
        public string? Memo { get; set; }
        public string Type { get; set; } = null!;
        public bool IsPending { get; set; }
        public List<string> Tags { get; set; } = new();
    }
}
