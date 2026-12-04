using System.ComponentModel.DataAnnotations;

namespace DiscussionBoard.Models
{
    public class Forum : EntityBase
    {
        [Required, MaxLength(50)] public string Name { get; set; } = string.Empty;
        [Required, MaxLength(250)] public string Description { get; set; } = string.Empty;

        public List<DiscussionThread> Threads { get; set; } = new List<DiscussionThread>();

    }
}
