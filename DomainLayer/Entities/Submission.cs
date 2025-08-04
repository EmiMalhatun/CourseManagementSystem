using DomainLayer.Shared;

namespace CourseManagementSystem.DomainLayer
{
    public class Submission
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public string Answer { get; set; }

        public DataStatus Status { get; set; }

        public Assignment Assignment { get; set; }
        public Student Student { get; set; }

    }
}