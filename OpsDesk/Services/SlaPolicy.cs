using OpsDesk.Models;

namespace OpsDesk.Services
{
    public static class SlaPolicy
    {
        public static TimeSpan GetDeadline(TicketPriority priority) => priority switch
        {
            TicketPriority.Critical => TimeSpan.FromHours(4),
            TicketPriority.High => TimeSpan.FromHours(8),
            TicketPriority.Medium => TimeSpan.FromHours(24),
            TicketPriority.Low => TimeSpan.FromHours(72),
            _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "Unknown Ticket Priority")
        };

        public static DateTime GetDueAt(TicketPriority priority, DateTime createdAtUtc)
        {
            return createdAtUtc + GetDeadline(priority);
        }

        public static bool IsOverdue(TicketStatus status, DateTime dueAtUtc, DateTime nowUtc)
        {
            if (status != TicketStatus.Resolved && status != TicketStatus.Closed
               && nowUtc > dueAtUtc)
                return true;
            else
                return false;
        }
    }
}
