using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class MerchantRepository : IMerchantRepository
    {
        private readonly ExpenseTrackerContext _context;

        public MerchantRepository(ExpenseTrackerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Merchant>> GetUserMerchantsAsync(int userId)
        {
            return await _context.Merchants
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<Merchant?> GetByIdAsync(int merchantId, int userId)
        {
            return await _context.Merchants
                .FirstOrDefaultAsync(m => m.MerchantId == merchantId && m.UserId == userId);
        }

        public async Task<Merchant> CreateAsync(Merchant merchant)
        {
            _context.Merchants.Add(merchant);
            await _context.SaveChangesAsync();
            return merchant;
        }

        public async Task<bool> UpdateAsync(Merchant merchant)
        {
            _context.Merchants.Update(merchant);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int merchantId, int userId)
        {
            var merchant = await _context.Merchants
                .FirstOrDefaultAsync(m => m.MerchantId == merchantId && m.UserId == userId);

            if (merchant == null) return false;

            _context.Merchants.Remove(merchant);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
