using Microsoft.EntityFrameworkCore;
using act2mid.Models;

namespace act2mid.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<UserRegistration> UserRegistrations { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // BUG FIX: Removed ValueGeneratedNever() which caused identity conflicts.
            // Student.Id is now a standard auto-increment primary key.
            // The README's manual migration workaround is no longer needed.
            base.OnModelCreating(modelBuilder);
        }
    }
}
