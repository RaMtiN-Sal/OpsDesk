using Microsoft.AspNetCore.Identity;

namespace OpsDesk.Models
{
    public class TicketHistory
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;
        public TicketStatus? FromStatus { get; set; }
        public TicketStatus ToStatus { get; set; }
        public required string ChangedById { get; set; }
        public IdentityUser ChangedBy { get; set; } = null!;
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
