using DomainLayer.Shared;
using System;

namespace CourseManagementSystem.DomainLayer
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }

        public DataStatus Status { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }

    }
}
