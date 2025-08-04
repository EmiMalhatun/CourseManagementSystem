using ApplicationLayer.DTO;


namespace ApplicationLayer.Abstract
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(int id);
        Task<StudentDto> CreateAsync(StudentAddDto dto);
        Task UpdateAsync(StudentUpdateDto dto);
        Task DeleteAsync(int id);

    }
}
