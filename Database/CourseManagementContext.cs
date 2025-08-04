using Microsoft.EntityFrameworkCore;
using CourseManagementSystem.DomainLayer;

namespace Database; // Bu namespace'e dikkat et
    public class CourseManagementContext : DbContext
    {
        public CourseManagementContext(DbContextOptions<CourseManagementContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses{ get; set; }
        public DbSet<Enrollment> Enrollments{ get; set; }
        public DbSet<Instructor> Instructors{ get; set; }
        public DbSet<Lesson> Lessons{ get; set; }
        public DbSet<Role> Roles{ get; set; }
        public DbSet<Submission> Submissions{ get; set; }
        public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CourseManagementContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}

