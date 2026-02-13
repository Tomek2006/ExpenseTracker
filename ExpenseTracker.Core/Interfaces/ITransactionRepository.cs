using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Interfaces
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetUserTransactionsAsync(
            int userId,
            int? accountId = null,
            int? categoryId = null,
            DateOnly? startDate = null,
            DateOnly? endDate = null,
            string? type = null);

        Task<Transaction?> GetByIdAsync(long transactionId, int userId);
        Task<Transaction> CreateAsync(Transaction transaction);
        Task<bool> UpdateAsync(Transaction transaction);
        Task<bool> DeleteAsync(long transactionId, int userId);

        Task<(decimal TotalIncome, decimal TotalExpenses)> GetMonthlySummaryAsync(
            int userId, int year, int month);

        Task<IEnumerable<(string CategoryName, string Color, decimal Amount)>>
            GetCategoryBreakdownAsync(int userId, DateOnly startDate, DateOnly endDate);

        Task<IEnumerable<(DateOnly Date, decimal Amount)>> GetDailySpendingAsync(
            int userId, int year, int month);

        Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(int userId, int count);
    }
}
