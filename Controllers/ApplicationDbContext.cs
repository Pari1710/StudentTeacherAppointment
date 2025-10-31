using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentTeacherAppointment.Models;
using System.Reflection.Emit;

namespace StudentTeacherAppointment.Controllers
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<TeacherAvailability> TeacherAvailabilities { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Prevent multiple cascade delete paths
            builder.Entity<Appointment>()
       .HasOne(a => a.Teacher)
       .WithMany(t => t.Appointments)
       .HasForeignKey(a => a.TeacherId)
       .OnDelete(DeleteBehavior.Restrict);  // <--- important!

            // Appointment ↔ Student relationship (can keep cascade delete)
            builder.Entity<Appointment>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
