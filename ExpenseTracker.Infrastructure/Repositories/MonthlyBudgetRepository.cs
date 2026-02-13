using ExpenseTracker.Core.DTOs.Budget;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class MonthlyBudgetRepository : IMonthlyBudgetRepository
    {
        private readonly ExpenseTrackerContext _context;

        public MonthlyBudgetRepository(ExpenseTrackerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MonthlyBudget>> GetByMonthAsync(int userId, string yearMonth)
        {
            return await _context.MonthlyBudgets
                .Where(b => b.UserId == userId && b.YearMonth == yearMonth)
                .Include(b => b.Category)
                .OrderBy(b => b.Category.Name)
                .ToListAsync();
        }

        public async Task<MonthlyBudget?> GetByIdAsync(int budgetId, int userId)
        {
            return await _context.MonthlyBudgets
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.BudgetId == budgetId && b.UserId == userId);
        }

        public async Task<MonthlyBudget> CreateAsync(MonthlyBudget budget)
        {
            _context.MonthlyBudgets.Add(budget);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(budget.BudgetId, budget.UserId))!;
        }

        public async Task<bool> UpdateAsync(MonthlyBudget budget)
        {
            _context.MonthlyBudgets.Update(budget);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int budgetId, int userId)
        {
            var budget = await _context.MonthlyBudgets
                .FirstOrDefaultAsync(b => b.BudgetId == budgetId && b.UserId == userId);

            if (budget == null) return false;

            _context.MonthlyBudgets.Remove(budget);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<BudgetVsActualDto>> GetBudgetVsActualAsync(
            int userId, string yearMonth)
        {
            var parts = yearMonth.Split('-');
            var year = int.Parse(parts[0]);
            var month = int.Parse(parts[1]);
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var budgets = await _context.MonthlyBudgets
                .Where(b => b.UserId == userId && b.YearMonth == yearMonth)
                .Include(b => b.Category)
                .ToListAsync();

            var actualSpending = await _context.Transactions
                .Where(t => t.UserId == userId
                          && t.Type == "EXPENSE"
                          && t.CategoryId != null
                          && t.OccurredAt >= startDate
                          && t.OccurredAt <= endDate)
                .GroupBy(t => t.CategoryId)
                .Select(g => new
                {
                    CategoryId = g.Key!.Value,
                    SpentAmount = g.Sum(t => Math.Abs(t.Amount))
                })
                .ToDictionaryAsync(x => x.CategoryId, x => x.SpentAmount);

            return budgets.Select(b =>
            {
                actualSpending.TryGetValue(b.CategoryId, out var spent);

                return new BudgetVsActualDto
                {
                    CategoryId = b.CategoryId,
                    CategoryName = b.Category.Name,
                    CategoryColor = b.Category.Color,
                    BudgetedAmount = b.Amount,
                    SpentAmount = spent,
                    RemainingAmount = b.Amount - spent
                };
            });
        }
    }
}
