using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public DataStatus Status { get; set; }

        public ICollection<Course> Courses { get; set; }
    }

    public class CategoryAddDto
    {

        public string Name { get; set; }

        public DataStatus Status { get; set; }

    }

    public class CategoryUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public DataStatus Status { get; set; }

       
    }
}
