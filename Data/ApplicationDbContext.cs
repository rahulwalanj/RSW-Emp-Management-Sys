
using rsw_Emp_Managment.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;



namespace rsw_Emp_Managment.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);

        //    builder.Entity<Employee>()
        //           .HasOne(e => e.ApplicationUser)
        //           .WithMany()
        //           .HasForeignKey(e => e.ApplicationUserId)
        //           .OnDelete(DeleteBehavior.SetNull);
        //}
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Attendance>()
                .HasIndex(a => new { a.EmployeeId, a.Date })
                .IsUnique();
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<QRAttendanceSession> QRAttendanceSessions { get; set; }

    }

}
