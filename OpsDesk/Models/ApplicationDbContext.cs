using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace OpsDesk.Models
{
    public class ApplicationDbContext : IdentityDbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet <Comment> Comments { get; set; }
        public DbSet <TicketHistory> TicketHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Ticket>().HasOne(t => t.Category).WithMany().HasForeignKey(t => t.CategoryId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ticket>().HasOne(t => t.CreatedBy).WithMany().HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ticket>().HasOne(t => t.AssignedTo).WithMany().HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comment>().HasOne(c => c.Ticket).WithMany(t => t.Comments).HasForeignKey(c => c.TicketId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comment>().HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TicketHistory>().HasOne(th => th.Ticket).WithMany(th => th.TicketHistories).HasForeignKey(th => th.TicketId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TicketHistory>().HasOne(th => th.ChangedBy).WithMany().HasForeignKey(th => th.ChangedById).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Category>().HasIndex(c => c.Name).IsUnique();
        }
    }
}
