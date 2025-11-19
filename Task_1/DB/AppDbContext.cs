using Microsoft.EntityFrameworkCore;
using Task_1.Models;
using WebAPI_Assignment.Models;

namespace Task_1.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=CourseDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Question 4: Data Seeding Implementation
            modelBuilder.Entity<Course>().HasData(
                new Course { ID = 1, Crs_name = "C#", Duration = 60, crs_desc = "C# Basics", DepartmentID = 1 }
            );

            modelBuilder.Entity<Department>().HasData(
                new Department { ID = 1, Name = "SD (Software Development)" }
                );


        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}