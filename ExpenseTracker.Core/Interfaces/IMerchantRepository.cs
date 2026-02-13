using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Interfaces
{
    public interface IMerchantRepository
    {
        Task<IEnumerable<Merchant>> GetUserMerchantsAsync(int userId);
        Task<Merchant?> GetByIdAsync(int merchantId, int userId);
        Task<Merchant> CreateAsync(Merchant merchant);
        Task<bool> UpdateAsync(Merchant merchant);
        Task<bool> DeleteAsync(int merchantId, int userId);
    }
}
