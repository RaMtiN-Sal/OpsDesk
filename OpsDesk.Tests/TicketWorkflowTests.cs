using OpsDesk.Models;
using OpsDesk.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpsDesk.Tests
{
    public class TicketWorkflowTests
    {
        [Fact]
        public void Admin_cannot_go_from_Pending_to_Resolved()
        {
            // Arrange
            var from = TicketStatus.Pending;
            var to = TicketStatus.Resolved;

            // Act
            var result = TicketWorkflow.CanTransition(
                from, to, Roles.Admin, isCreator: false, isAssignee: false);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Creator_can_cancel_an_open_ticket()
        {
            var result = TicketWorkflow.CanTransition(
                TicketStatus.Open, TicketStatus.Closed, Roles.Employee,
                isCreator: true, isAssignee: false);

            Assert.True(result);
        }

        [Theory]
        [InlineData(TicketStatus.Open,TicketStatus.InProgress)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Pending)]
        [InlineData(TicketStatus.Pending, TicketStatus.InProgress)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
        public void Technician_who_is_not_assignee_cannot_transition(TicketStatus from, TicketStatus to)
        {
            var result = TicketWorkflow.CanTransition(from, to, Roles.Technician, isCreator: false, isAssignee: false);

            // what we expect to see
            Assert.False(result);
        }
        [Theory]
        [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Pending)]
        [InlineData(TicketStatus.Pending, TicketStatus.InProgress)]
        [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
        public void Technician_who_is_assignee_can_transition(TicketStatus from, TicketStatus to)
        {
            var result = TicketWorkflow.CanTransition(from, to, Roles.Technician, isCreator: false, isAssignee: true);

            // what we expect to see
            Assert.True(result);
        }

        [Fact]
        public void Admin_cannot_do_any_transition_outside_map()
        {
            var allowed = new HashSet<(TicketStatus from, TicketStatus to)>
            {
                (TicketStatus.Open, TicketStatus.InProgress),
                (TicketStatus.InProgress, TicketStatus.Pending),
                (TicketStatus.Pending, TicketStatus.InProgress),
                (TicketStatus.InProgress, TicketStatus.Resolved),
                (TicketStatus.Open, TicketStatus.Closed)
            };
            foreach (var from in Enum.GetValues<TicketStatus>())
                foreach (var to in Enum.GetValues<TicketStatus>())
                {
                    if (allowed.Contains((from, to))) continue;

                    var result = TicketWorkflow.CanTransition(
                        from, to, Roles.Admin, isCreator: true, isAssignee: true);

                    Assert.False(result, $"{from} -> {to} should be forbidden");
                }    

        }
    }
}
