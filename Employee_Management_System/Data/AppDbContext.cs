using Employee_Management_System.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; } = default!;
        public DbSet<Department> Departments { get; set; } = default!;
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; } = default!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Department>()
                .HasIndex(d => d.Name)
                .IsUnique();

            builder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            builder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AttendanceRecord>()
                .HasIndex(static a => new { a.EmployeeId, a.Date })
                .IsUnique();

            // NEW: one AppUser -> one Employee (optional); FK stored on Employee.AppUserId
            builder.Entity<Employee>()
                .HasIndex(e => e.AppUserId)
                .IsUnique();

            builder.Entity<Employee>()
                .HasOne(e => e.AppUser)
                .WithOne(u => u.Employee)      // AppUser.Employee navigation
                .HasForeignKey<Employee>(e => e.AppUserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);


        }
    }
}
