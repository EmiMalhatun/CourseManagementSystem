using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Abstract
{
    public interface IInstructorService
    {
        Task<IEnumerable<InstructorDto>> GetAllAsync();
        Task<InstructorDto?> GetByIdAsync(int id);
        Task<InstructorDto> CreateAsync(InstructorAddDto dto);
        Task UpdateAsync(InstructorUpdateDto dto);
        Task DeleteAsync(int id);


    }
}
