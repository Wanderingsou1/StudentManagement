using Microsoft.EntityFrameworkCore;
using StudentPortal.Models;

namespace StudentPortal.Data
{
    public class MyAppContext : DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "Computer Science" },
                new Department { DepartmentId = 2, DepartmentName = "Electrical Engineering" },
                new Department { DepartmentId = 3, DepartmentName = "Business Administration" }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
