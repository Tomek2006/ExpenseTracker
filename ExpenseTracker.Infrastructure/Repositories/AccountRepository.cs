using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ExpenseTrackerContext _context;

        public AccountRepository(ExpenseTrackerContext context)
        {
            _context = context;
        }

        public async Task<Account> CreateAccountAsync(Account account)
        {
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
            return account;
        }

        public async Task<bool> DeleteAccountAsync(int accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);

            if (account == null)
            {
                return false;
            }

            _context.Accounts.Remove(account);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Account?> GetSpecificAccountAsync(int accountId, int userId)
        {
            return await _context.Accounts
                .Where(a => a.AccountId == accountId && a.UserId == userId && !a.IsArchived)
                .Include(a => a.CurrencyCodeNavigation)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Account>> GetUserAccountsAsync(int userId)
        {
            return await _context.Accounts
                .Where(a => a.UserId == userId && !a.IsArchived)
                .Include(a => a.CurrencyCodeNavigation)
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<bool> UpdateAccountAsync(Account account)
        {
            _context.Accounts.Update(account);
            int rowsAffected = await _context.SaveChangesAsync();

            return rowsAffected > 0;
        }
    }
}
