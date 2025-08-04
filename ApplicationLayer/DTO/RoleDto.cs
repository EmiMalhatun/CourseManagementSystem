using DomainLayer.Shared;

namespace ApplicationLayer.DTO
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public DataStatus Status { get; set; }
    }

    public class RoleAddDto
    {
        public string Name { get; set; } = default!;
        public DataStatus Status { get; set; }
    }

    public class RoleUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public DataStatus Status { get; set; }
    }
}
