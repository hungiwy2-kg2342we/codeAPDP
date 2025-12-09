using Microsoft.EntityFrameworkCore;
using SE07203_F1.Models;

namespace SE07203_F1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // --- DbSet ---
        public DbSet<Role> Roles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<ClassSection> ClassSections { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<ClassSession> ClassSessions { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Accounts - Role
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Role)
                .WithMany(r => r.Accounts)
                .HasForeignKey(a => a.RoleId)
                .IsRequired();

            // 2. Lecturers
            modelBuilder.Entity<Lecturer>()
                .HasOne(l => l.Account)
                .WithOne()
                .HasForeignKey<Lecturer>(l => l.AccountId)
                .IsRequired();

            modelBuilder.Entity<Lecturer>()
                .HasOne(l => l.Department)
                .WithMany(d => d.Lecturers)
                .HasForeignKey(l => l.DepartmentId)
                .IsRequired();

            // 3. Students
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Account)
                .WithOne()
                .HasForeignKey<Student>(s => s.AccountId)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId)
                .IsRequired();

            // 4. Enrollment - Student / ClassSection / ConfirmationBy
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .IsRequired();

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.ClassSection)
                .WithMany(cs => cs.Enrollments)
                .HasForeignKey(e => e.ClassSectionId)
                .IsRequired();

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.ConfirmationBy)
                .WithMany()
                .HasForeignKey(e => e.ConfirmationByAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            // 5. ClassSection - Course / Lecturer
            modelBuilder.Entity<ClassSection>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.ClassSections)
                .HasForeignKey(cs => cs.CourseId)
                .IsRequired();

            modelBuilder.Entity<ClassSection>()
                .HasOne(cs => cs.Lecturer)
                .WithMany(l => l.ClassSections)
                .HasForeignKey(cs => cs.LecturerId)
                .IsRequired();

            // 6. UserProfile - Account
            modelBuilder.Entity<UserProfile>()
                .HasOne(p => p.Account)
                .WithOne(a => a.UserProfile)
                .HasForeignKey<UserProfile>(p => p.AccountId)
                .IsRequired();
        }
    }
}
