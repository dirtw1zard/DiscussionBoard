using System.ComponentModel.DataAnnotations;

namespace DiscussionBoard.Models
{
    public class DiscussionBase : EntityBase
    {
        [Required, MaxLength(50)] public string Title { get; set; } = string.Empty;
        [Required, MaxLength(250)] public string Content { get; set; } = string.Empty;

        public DateTimeOffset CreatedOn { get; set; }

        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser ApplicationUser { get; set; }


    }
}
