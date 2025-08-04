using DomainLayer.Shared;
using System.Collections.Generic;

namespace CourseManagementSystem.DomainLayer
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public DataStatus Status { get; set; }

        public ICollection<Course> Courses { get; set; }

    }
}
