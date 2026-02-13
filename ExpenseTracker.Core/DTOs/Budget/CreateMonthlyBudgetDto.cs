namespace ExpenseTracker.Core.DTOs.Budget
{
    public class CreateMonthlyBudgetDto
    {
        public int CategoryId { get; set; }
        public string YearMonth { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}
