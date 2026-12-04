using DiscussionBoard.Data;
using DiscussionBoard.Models;
using Microsoft.EntityFrameworkCore;

namespace DiscussionBoard.Services
{
    public class DiscussionThreadService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<DiscussionThreadService> _logger;

        public DiscussionThreadService(ApplicationDbContext dbContext, ILogger<DiscussionThreadService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<DiscussionThread?> GetAsync(int id)
        {
            return await _dbContext.DiscussionThreads
                .Include(d => d.ApplicationUser)
                .Include(d => d.Forum)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<DiscussionThread>> GetForForumsAsync(int forumId)
        {
            var threads = await _dbContext.DiscussionThreads
                .Include(d => d.ApplicationUser)
                .Where(a => a.ForumId == forumId && !a.IsDeleted)
                .ToListAsync();
            return threads;
        }

        public async Task AddAsync(DiscussionThread thread)
        {
            _dbContext.DiscussionThreads.Add(thread);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(DiscussionThread thread)
        {
            _dbContext.DiscussionThreads.Update(thread);
            await _dbContext.SaveChangesAsync();
        }
    }
}
