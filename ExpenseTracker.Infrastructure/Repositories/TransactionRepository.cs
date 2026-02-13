using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ExpenseTrackerContext _context;

        public TransactionRepository(ExpenseTrackerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transaction>> GetUserTransactionsAsync(
            int userId,
            int? accountId = null,
            int? categoryId = null,
            DateOnly? startDate = null,
            DateOnly? endDate = null,
            string? type = null)
        {
            IQueryable<Transaction> query = _context.Transactions
                .Where(t => t.UserId == userId);

            if (accountId.HasValue)
                query = query.Where(t => t.AccountId == accountId.Value);

            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId.Value);

            if (startDate.HasValue)
                query = query.Where(t => t.OccurredAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.OccurredAt <= endDate.Value);

            if (!string.IsNullOrEmpty(type))
                query = query.Where(t => t.Type == type);

            return await query
                .Include(t => t.Account)
                .Include(t => t.Category)
                .Include(t => t.Merchant)
                .Include(t => t.TransactionTags)
                    .ThenInclude(tt => tt.Tag)
                .OrderByDescending(t => t.OccurredAt)
                .ThenByDescending(t => t.TransactionId)
                .ToListAsync();
        }

        public async Task<Transaction?> GetByIdAsync(long transactionId, int userId)
        {
            return await _context.Transactions
                .Include(t => t.Account)
                .Include(t => t.Category)
                .Include(t => t.Merchant)
                .Include(t => t.TransactionTags)
                    .ThenInclude(tt => tt.Tag)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId && t.UserId == userId);
        }

        public async Task<Transaction> CreateAsync(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(transaction.TransactionId, transaction.UserId))!;
        }

        public async Task<bool> UpdateAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(long transactionId, int userId)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId && t.UserId == userId);

            if (transaction == null) return false;

            _context.Transactions.Remove(transaction);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<(decimal TotalIncome, decimal TotalExpenses)> GetMonthlySummaryAsync(
            int userId, int year, int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var transactions = await _context.Transactions
                .Where(t => t.UserId == userId
                          && t.OccurredAt >= startDate
                          && t.OccurredAt <= endDate
                          && t.Type != "TRANSFER")
                .ToListAsync();

            var totalIncome = transactions
                .Where(t => t.Type == "INCOME")
                .Sum(t => t.Amount);

            var totalExpenses = transactions
                .Where(t => t.Type == "EXPENSE")
                .Sum(t => Math.Abs(t.Amount));

            return (totalIncome, totalExpenses);
        }

        public async Task<IEnumerable<(string CategoryName, string Color, decimal Amount)>>
            GetCategoryBreakdownAsync(int userId, DateOnly startDate, DateOnly endDate)
        {
            var breakdown = await _context.Transactions
                .Where(t => t.UserId == userId
                          && t.Type == "EXPENSE"
                          && t.CategoryId != null
                          && t.OccurredAt >= startDate
                          && t.OccurredAt <= endDate)
                .Include(t => t.Category)
                .GroupBy(t => new { t.Category!.Name, t.Category.Color })
                .Select(g => new
                {
                    CategoryName = g.Key.Name,
                    Color = g.Key.Color,
                    Amount = g.Sum(t => Math.Abs(t.Amount))
                })
                .OrderByDescending(x => x.Amount)
                .ToListAsync();

            return breakdown.Select(b => (b.CategoryName, b.Color, b.Amount));
        }

        public async Task<IEnumerable<(DateOnly Date, decimal Amount)>> GetDailySpendingAsync(
            int userId, int year, int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var daily = await _context.Transactions
                .Where(t => t.UserId == userId
                          && t.Type == "EXPENSE"
                          && t.OccurredAt >= startDate
                          && t.OccurredAt <= endDate)
                .GroupBy(t => t.OccurredAt)
                .Select(g => new
                {
                    Date = g.Key,
                    Amount = g.Sum(t => Math.Abs(t.Amount))
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return daily.Select(d => (d.Date, d.Amount));
        }

        public async Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(int userId, int count)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Account)
                .Include(t => t.Category)
                .OrderByDescending(t => t.OccurredAt)
                .ThenByDescending(t => t.TransactionId)
                .Take(count)
                .ToListAsync();
        }
    }
}
