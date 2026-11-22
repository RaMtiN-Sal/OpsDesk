using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace OpsDesk.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public required string Title { get; set; }
        [Required]
        [MaxLength(1000)]
        public required string Description { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        [Required]
        public required string CreatedById { get; set; }
        public IdentityUser CreatedBy { get; set; } = null!;
        public string? AssignedToId { get; set; }
        public IdentityUser? AssignedTo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public DateTime DueAt { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = [];
        public ICollection<Comment> Comments { get; set; } = [];
        public ICollection<TicketHistory> TicketHistories { get; set; } = [];

    }
}
