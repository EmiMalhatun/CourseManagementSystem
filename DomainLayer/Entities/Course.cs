using DomainLayer.Shared;
using System.Collections.Generic;

namespace CourseManagementSystem.DomainLayer
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int InstructorId { get; set; }

        public DataStatus Status { get; set; }
        public int CategoryId { get; set; }

        public Instructor Instructor { get; set; }
        public Category Category { get; set; }
        public ICollection<Lesson> Lessons { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }

    }
}