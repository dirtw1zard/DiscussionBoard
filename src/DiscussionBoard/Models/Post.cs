namespace DiscussionBoard.Models
{
    public class Post : DiscussionBase
    {
        public int DiscussionThreadId { get; set; }
        public DiscussionThread DiscussionThread { get; set; }

        public string ApplicationUserId { get; set; }
        public ApplicationUser User  { get; set; }

        //todo: post has many post replies
        public int ParentPostId { get; set; } //todo: make nullable, parentpost optional
        public Post ParentPost { get; set; }



    }
}
