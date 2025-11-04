using Microsoft.EntityFrameworkCore;
namespace EventEase.Web.Data
{
    // Inherit from DbContext to satisfy EF Core requirements and fix CS0311/CS1729
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> option) : base(option)
        {

        }
        public DbSet<EventEase.Web.Models.Entities.Event> Events { get; set; }//table name events
        public DbSet<EventEase.Web.Models.Entities.AddEvent> AddEvents { get; set; }
        public DbSet<EventEase.Web.Models.Entities.BookEvent> VisitorList { get; set; }
    }
}
