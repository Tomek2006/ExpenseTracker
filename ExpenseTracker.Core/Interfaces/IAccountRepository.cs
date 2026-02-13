using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Interfaces
{
    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetUserAccountsAsync(int userId);
        Task<Account?> GetSpecificAccountAsync(int accountId, int userId);
        Task<Account> CreateAccountAsync(Account account);
        Task<bool> UpdateAccountAsync(Account account);
        Task<bool> DeleteAccountAsync(int accountId);

    }
}
