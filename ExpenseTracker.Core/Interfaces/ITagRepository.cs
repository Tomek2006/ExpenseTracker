using ExpenseTracker.Core.Entities;

namespace ExpenseTracker.Core.Interfaces
{
    public interface ITagRepository
    {
        Task<IEnumerable<Tag>> GetUserTagsAsync(int userId);
        Task<Tag?> GetByIdAsync(int tagId, int userId);
        Task<Tag> CreateAsync(Tag tag);
        Task<bool> UpdateAsync(Tag tag);
        Task<bool> DeleteAsync(int tagId, int userId);
    }
}
