using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using AutoMapper;

namespace ApplicationLayer.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            

            //User
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserAddDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
            CreateMap<User, UserUpdateDto>().ReverseMap();
            CreateMap<User, UserDeleteDto>().ReverseMap();

            //Role
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<Role, RoleAddDto>().ReverseMap();
            CreateMap<Role, RoleUpdateDto>().ReverseMap();

            //Submission
            CreateMap<Submission, SubmissionDto>().ReverseMap();
            CreateMap<Submission, SubmissionAddDto>().ReverseMap();
            CreateMap<Submission, SubmissionUpdateDto>().ReverseMap();

            //Student
            CreateMap<Student, StudentDto>().ReverseMap();
            CreateMap<Student, StudentAddDto>().ReverseMap();
            CreateMap<Student, StudentUpdateDto>().ReverseMap();

            //Instructor
            CreateMap<Instructor, InstructorDto>().ReverseMap();
            CreateMap<Instructor, InstructorAddDto>().ReverseMap();
            CreateMap<Instructor, InstructorUpdateDto>().ReverseMap();

            //Course
            CreateMap<Course, CourseDto>().ReverseMap();
            CreateMap<Course, CourseAddDto>().ReverseMap();
            CreateMap<Course, CourseUpdateDto>().ReverseMap();

            //Category
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Category, CategoryAddDto>().ReverseMap();
            CreateMap<Category, CategoryUpdateDto>().ReverseMap();

            //Lesson
            CreateMap<Lesson, LessonDto>().ReverseMap();
            CreateMap<Lesson, LessonAddDto>().ReverseMap();
            CreateMap<Lesson, LessonUpdateDto>().ReverseMap();

            //Enrollment
            CreateMap<Enrollment, EnrollmentDto>().ReverseMap();
            CreateMap<Enrollment, EnrollmentAddDto>().ReverseMap();
            CreateMap<Enrollment, EnrollmentUpdateDto>().ReverseMap();

            //Assignment
            CreateMap<Assignment, AssignmentDto>().ReverseMap();
            CreateMap<Assignment, AssignmentAddDto>().ReverseMap();
            CreateMap<Assignment, AssignmentUpdateDto>().ReverseMap();
        }

    }
}
