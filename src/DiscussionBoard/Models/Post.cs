namespace DiscussionBoard.Models
{
    public class Post : DiscussionBase
    {
        public DateTimeOffset CreatedAt { get; set; }
        public int DiscussionThreadId { get; set; }
        public DiscussionThread DiscussionThread { get; set; }

        public string ApplicationUserId { get; set; }
        public ApplicationUser User  { get; set; }

        public ICollection<Post> Replies { get; set; } = new List<Post>();
        public int? ParentPostId { get; set; }
        public Post? ParentPost { get; set; }



    }
}
