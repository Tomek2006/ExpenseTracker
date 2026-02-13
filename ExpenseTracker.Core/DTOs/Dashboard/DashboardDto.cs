namespace ExpenseTracker.Core.DTOs.Dashboard
{
    public class DashboardDto
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetAmount { get; set; }
        public List<CategoryBreakdownItem> CategoryBreakdown { get; set; } = new();
        public List<DailySpendingItem> DailySpending { get; set; } = new();
        public List<RecentTransactionItem> RecentTransactions { get; set; } = new();
        public List<AccountBalanceItem> AccountBalances { get; set; } = new();
    }

    public class CategoryBreakdownItem
    {
        public string CategoryName { get; set; } = null!;
        public string Color { get; set; } = null!;
        public decimal Amount { get; set; }
    }

    public class DailySpendingItem
    {
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
    }

    public class RecentTransactionItem
    {
        public long TransactionId { get; set; }
        public DateOnly OccurredAt { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = null!;
        public string? CategoryName { get; set; }
        public string? Memo { get; set; }
        public string AccountName { get; set; } = null!;
    }

    public class AccountBalanceItem
    {
        public int AccountId { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public decimal Balance { get; set; }
        public string CurrencySymbol { get; set; } = null!;
    }
}
