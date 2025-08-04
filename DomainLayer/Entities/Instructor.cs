using DomainLayer.Shared;

namespace CourseManagementSystem.DomainLayer
{
    public class Instructor
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Bio { get; set; }

        public DataStatus Status { get; set; }

        public User User { get; set; }

    }
}