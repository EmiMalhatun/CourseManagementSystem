using DomainLayer.Shared;

namespace CourseManagementSystem.DomainLayer
{
    public class Lesson
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int CourseId { get; set; }

        public DataStatus Status { get; set; }

        public Course Course { get; set; }

    }
}
