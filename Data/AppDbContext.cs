using ITISystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ITISystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
            
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CrsResult> CrsResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
            .Property(s => s.DepartmentId)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

            modelBuilder.Entity<Instructor>()
            .Property(s => s.InstructorId)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

            modelBuilder.Entity<Trainee>()
            .Property(s => s.TraineeId)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

            modelBuilder.Entity<Course>()
            .Property(s => s.CourseId)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

            modelBuilder.Entity<CrsResult>()
            .Property(s => s.CrsResultId)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

            modelBuilder.Entity<Instructor>()
            .Property(i => i.Salary)
            .HasColumnType("decimal(18,2)");
        }
    }
}
