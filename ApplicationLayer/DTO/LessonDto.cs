using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class LessonDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int CourseId { get; set; }

        public DataStatus Status { get; set; }

        public Course Course { get; set; }
    }

    public class LessonAddDto
    {
       
        public string Title { get; set; }
        public string Content { get; set; }
        public int CourseId { get; set; }

        public DataStatus Status { get; set; }

        
    }
    public class LessonUpdateDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int CourseId { get; set; }

        public DataStatus Status { get; set; }

    }
}
