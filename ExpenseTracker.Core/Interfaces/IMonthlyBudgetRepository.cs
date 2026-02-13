using ExpenseTracker.Core.DTOs.Budget;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Interfaces
{
    public interface IMonthlyBudgetRepository
    {
        Task<IEnumerable<MonthlyBudget>> GetByMonthAsync(int userId, string yearMonth);
        Task<MonthlyBudget?> GetByIdAsync(int budgetId, int userId);
        Task<MonthlyBudget> CreateAsync(MonthlyBudget budget);
        Task<bool> UpdateAsync(MonthlyBudget budget);
        Task<bool> DeleteAsync(int budgetId, int userId);
        Task<IEnumerable<BudgetVsActualDto>> GetBudgetVsActualAsync(
            int userId, string yearMonth);
    }
}
