using OpsDesk.Models;

namespace OpsDesk.Services
{
    public class TicketWorkflow
    {
        public static bool CanTransition(TicketStatus from, TicketStatus to, string role, bool isCreator, bool isAssignee)
        {
            var isAdmin = role == Roles.Admin;
            var isTechnician = role == Roles.Technician;

            return (from, to) switch
            {
                (TicketStatus.Open, TicketStatus.InProgress)
                    => isAdmin || (isTechnician && isAssignee),
                (TicketStatus.InProgress, TicketStatus.Pending)
                    => isAdmin || (isTechnician && isAssignee),
                (TicketStatus.Pending, TicketStatus.InProgress)
                    => isAdmin || (isTechnician && isAssignee),
                (TicketStatus.InProgress, TicketStatus.Resolved)
                    => isAdmin || (isTechnician && isAssignee),
                (TicketStatus.Open, TicketStatus.Closed)
                    => isAdmin || isCreator,


                _ => false
            };
        }
    }
}
