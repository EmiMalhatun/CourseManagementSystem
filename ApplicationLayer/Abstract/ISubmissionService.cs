using ApplicationLayer.DTO;

namespace ApplicationLayer.Abstract
{
    public interface ISubmissionService
    {
        Task<IEnumerable<SubmissionDto>> GetAllAsync();
        Task<SubmissionDto?> GetByIdAsync(int id);
        Task<SubmissionDto> CreateAsync(SubmissionAddDto dto);
        Task UpdateAsync(SubmissionUpdateDto dto);
        Task DeleteAsync(int id);


    }
}
