using DomainLayer.Shared;
using System.Collections.Generic;

namespace CourseManagementSystem.DomainLayer
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } // Admin, Instructor, Student

        public ICollection<User> Users { get; set; }

        public DataStatus Status { get; set; }

    }
}
