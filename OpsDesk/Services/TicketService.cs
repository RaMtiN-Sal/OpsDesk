using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpsDesk.Models;

namespace OpsDesk.Services
{
    public class TicketService(ApplicationDbContext db, TimeProvider time)
    {
        public async Task<int?> CreateAsync(CreateTicketInput input, string userId)
        {
            var now = time.GetUtcNow().UtcDateTime;

            var CategoryisValid = await db.Categories.AnyAsync(c => c.Id == input.CategoryId && c.IsActive); // Checking Category
            if (!CategoryisValid)
            {
                return null;
            }

            var ticket = new Ticket
            {
                Title = input.Title.Trim(),
                Description = input.Description.Trim(),
                CategoryId = input.CategoryId,
                Priority = input.Priority,


                CreatedById = userId,
                Status = TicketStatus.Open,
                CreatedAt = now,
                DueAt = SlaPolicy.GetDueAt(input.Priority, now),
            };

            ticket.TicketHistories.Add(new TicketHistory
            {
                FromStatus = null,
                ToStatus = TicketStatus.Open,
                ChangedById = userId,
                ChangedAt = now,

            });

            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();
            return ticket.Id;

        }

        public async Task<List<Category>> GetActiveCategoriesAsync()
        {
            return await db.Categories.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<List<Ticket>> ListAsync(string userId, bool seesAll)
        {
            var query = db.Tickets.AsNoTracking();

            if (!seesAll)
            {
                query = query.Where(t => t.CreatedById == userId);
            }

            return await query.Include(t => t.Category).OrderByDescending(t => t.CreatedAt).ToListAsync();
        }





    }
}
