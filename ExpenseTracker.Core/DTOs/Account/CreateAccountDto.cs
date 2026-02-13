namespace ExpenseTracker.Core.DTOs.Account
{
    public class CreateAccountDto
    {
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string CurrencyCode { get; set; } = null!;
        public decimal OpeningBalance { get; set; }
    }
}
