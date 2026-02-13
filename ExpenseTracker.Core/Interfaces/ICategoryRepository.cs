using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetUserCategoriesAsync(int userId);
        Task<Category?> GetByIdAsync(int categoryId, int userId);
        Task<Category> CreateAsync(Category category);
        Task<bool> UpdateAsync(Category category);
        Task<bool> ArchiveAsync(int categoryId, int userId);
    }
}
