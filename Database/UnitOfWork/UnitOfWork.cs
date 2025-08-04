using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;
using Database.Repositories;

namespace Database.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CourseManagementContext _context;

        public IRepository<User> Users { get; }
        public IRepository<Role> Roles { get; }

        public IRepository<Submission> Submissions { get; }

        public IRepository<Student> Students{ get; }
        public IRepository<Instructor> Instructors{ get; }
        public IRepository<Course> Courses{ get; }
        public IRepository<Category> Categories{ get; }
        public IRepository<Lesson> Lessones{ get; }
        public IRepository<Enrollment> Enrollments{ get; }
        public IRepository<Assignment> Assignments{ get; }
        // … diğer repository’ler

        public UnitOfWork(CourseManagementContext context)
        {
            _context = context;
            Users = new Repository<User>(_context);
            Roles = new Repository<Role>(_context);
            Submissions = new Repository<Submission>(_context);
            Students = new Repository<Student>(_context);
            Instructors = new Repository<Instructor>(_context);
            Courses = new Repository<Course>(_context);
            Categories = new Repository<Category>(_context);
            Lessones = new Repository<Lesson>(_context);
            Enrollments = new Repository<Enrollment>(_context);
            Assignments = new Repository<Assignment>(_context);
            // …  diğer repository’ler
        }

        public async Task<int> CommitAsync() =>
            await _context.SaveChangesAsync();

        public void Dispose() =>
            _context.Dispose();
    }
}
