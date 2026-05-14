using System.Data.Entity;

namespace _129_14_KMC.API.Models
{
    public class EventDBContext : DbContext
    {
        public EventDBContext() : base("name=kmc_event_129_14")
        {
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().ToTable("Category");
            modelBuilder.Entity<Event>().ToTable("Events");
            modelBuilder.Entity<Registration>().ToTable("Registrations");
        }
    }
}