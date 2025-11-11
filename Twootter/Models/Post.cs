using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Twootter.Models
{
    public class Post
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(140)]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }
        public bool IsEdited { get; set; }
        public string OwnerId { get; set; } = string.Empty;
        public IdentityUser? Owner { get; set; }
    }
}
