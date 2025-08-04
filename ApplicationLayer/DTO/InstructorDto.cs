using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTO;

public class InstructorDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Bio { get; set; }

    public DataStatus Status { get; set; }

    public User User { get; set; }
}
public class InstructorAddDto
{
    public int UserId { get; set; }
    public string Bio { get; set; }

    public DataStatus Status { get; set; }

}

public class InstructorUpdateDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Bio { get; set; }

    public DataStatus Status { get; set; }

    
}

