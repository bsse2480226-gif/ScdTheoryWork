using Microsoft.EntityFrameworkCore;

using MVCFirstApplication.Models.Entity;

namespace MVCFirstApplication.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasIndex(u => u.EmailAddress).IsUnique();
        }
        public DbSet<User> Users { get; set; }
    }
}
