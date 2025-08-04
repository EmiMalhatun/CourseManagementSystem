using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class AssignmentDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Question { get; set; }
        public int CourseId { get; set; }

        public DataStatus Status { get; set; }

        public Course Course { get; set; }
    }

    public class AssignmentAddDto
    {
        
        public string Title { get; set; }
        public string Question { get; set; }
        public int CourseId { get; set; }

        public DataStatus Status { get; set; }

       
    }

    public class AssignmentUpdateDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Question { get; set; }
        public int CourseId { get; set; }

        public DataStatus Status { get; set; }

    }
}
