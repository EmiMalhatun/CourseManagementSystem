using ApplicationLayer.DTO;

namespace ApplicationLayer.Abstract
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllAsync();
        Task<RoleDto?> GetByIdAsync(int id);
        Task<RoleDto> CreateAsync(RoleAddDto dto);
        Task UpdateAsync( RoleUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
