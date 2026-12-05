using OpsDesk.Models;
using System.ComponentModel.DataAnnotations;

namespace OpsDesk.Services
{
    public class CreateTicketInput
    {
        [Required, MaxLength(100)]
        public string Title { get; set; } = "";

        [Required, MaxLength(1000)]
        public string Description { get; set; } = "";

        public int CategoryId { get; set; }

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    }
}
