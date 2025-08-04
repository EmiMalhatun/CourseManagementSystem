using DomainLayer.Shared;

namespace ApplicationLayer.DTO
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int RoleId { get; set; }
        public DataStatus Status { get; set; }

        public RoleDto? Role { get; set; }
    }
    public class UserAddDto
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int RoleId { get; set; }
        public string Password { get; set; } = default!;
        public DataStatus Status { get; set; }

    }
    public class UserUpdateDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int RoleId { get; set; }
        public DataStatus Status { get; set; }

    }

    public class UserDeleteDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int RoleId { get; set; }
        public DataStatus Status { get; set; } = DataStatus.Deleted;
    }
}
