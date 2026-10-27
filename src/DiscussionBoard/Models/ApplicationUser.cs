using Microsoft.AspNetCore.Identity;

namespace DiscussionBoard.Models
{
    public class ApplicationUser : IdentityUser
    {
        public List<DiscussionThread> UserThreads { get; set; } = new List<DiscussionThread>();
        public List<Post> UserPosts { get; set; } = new List<Post>();
    }
}
