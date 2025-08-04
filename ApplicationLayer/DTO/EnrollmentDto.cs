using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }

        public DataStatus Status { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }
    }

    public class EnrollmentAddDto
    {
        
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }

        public DataStatus Status { get; set; }

     
    }
    public class EnrollmentUpdateDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }

        public DataStatus Status { get; set; }

       
    }
}
