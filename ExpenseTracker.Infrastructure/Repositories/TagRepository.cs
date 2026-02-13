using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces;
using ExpenseTracker.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly ExpenseTrackerContext _context;

        public TagRepository(ExpenseTrackerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tag>> GetUserTagsAsync(int userId)
        {
            return await _context.Tags
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<Tag?> GetByIdAsync(int tagId, int userId)
        {
            return await _context.Tags
                .FirstOrDefaultAsync(t => t.TagId == tagId && t.UserId == userId);
        }

        public async Task<Tag> CreateAsync(Tag tag)
        {
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task<bool> UpdateAsync(Tag tag)
        {
            _context.Tags.Update(tag);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int tagId, int userId)
        {
            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.TagId == tagId && t.UserId == userId);

            if (tag == null) return false;

            _context.Tags.Remove(tag);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
