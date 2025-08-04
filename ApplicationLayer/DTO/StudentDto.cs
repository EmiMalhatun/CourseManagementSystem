using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;

namespace ApplicationLayer.DTO;

public class StudentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public DataStatus Status { get; set; }

    public User User { get; set; }

}
public class StudentAddDto
{
    public int UserId { get; set; }

    public DataStatus Status { get; set; }

}
public class StudentUpdateDto
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public DataStatus Status { get; set; }

}