namespace ExpenseTracker.Core.DTOs.Budget
{
    public class MonthlyBudgetDto
    {
        public int BudgetId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategoryColor { get; set; } = null!;
        public string YearMonth { get; set; } = null!;
        public decimal Amount { get; set; }
    }

    public class BudgetVsActualDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategoryColor { get; set; } = null!;
        public decimal BudgetedAmount { get; set; }
        public decimal SpentAmount { get; set; }
        public decimal RemainingAmount { get; set; }
    }
}
