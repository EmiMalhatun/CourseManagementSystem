using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO
{
    public class SubmissionDto
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public string Answer { get; set; } = default!;

        public DataStatus Status { get; set; }

        public Assignment Assignment { get; set; } = default!;
        public Student Student { get; set; } = default!;
    }
    public class SubmissionAddDto
    {
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }

        public DataStatus Status { get; set; }

    }
    public class SubmissionUpdateDto
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }

        public DataStatus Status { get; set; }

    }
}
