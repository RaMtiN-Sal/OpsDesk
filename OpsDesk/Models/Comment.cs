using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace OpsDesk.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;
        public required string AuthorId { get; set; }
        public IdentityUser Author { get; set; } = null!;
        [Required]
        [MaxLength(2000)]
        public required string Body { get; set; }
        public bool IsInternal { get; set; } = false; // default
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
