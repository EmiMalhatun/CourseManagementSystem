using ApplicationLayer.DTO;

namespace ApplicationLayer.Abstract
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto> CreateAsync(UserAddDto dto);
        Task UpdateAsync(UserUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
