using System.Threading.Tasks;
using System;

namespace CourseManagementSystem.DomainLayer.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Role> Roles { get; }

        IRepository<Submission> Submissions { get; }
        IRepository<Student> Students { get; }
        IRepository<Instructor> Instructors { get; }
        IRepository<Course> Courses { get; }
        IRepository<Category> Categories { get; }
        IRepository<Lesson> Lessones { get; }
        IRepository<Enrollment> Enrollments { get; }
        IRepository<Assignment> Assignments { get; }
        // … diğer repository’ler
        Task<int> CommitAsync();
    }
}
