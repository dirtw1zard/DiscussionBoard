using DiscussionBoard.Data;
using DiscussionBoard.Models;
using Microsoft.EntityFrameworkCore;

namespace DiscussionBoard.Services
{
    public class PostService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<PostService> _logger;

        public PostService(ApplicationDbContext context, ILogger<PostService> logger)
        {
            _dbContext = context;
            _logger = logger;
        }

        public async Task<List<Post>> GetForThreadAsync(int threadId)
        {
            return await _dbContext.Posts
                .Include(p => p.ApplicationUser)
                .Where(p => p.DiscussionThreadId == threadId && !p.IsDeleted)
                .ToListAsync();
        }

        public async Task<Post?> GetAsync(int id)
        {
            return await  _dbContext.Posts
                .Include(p => p.ApplicationUser)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
