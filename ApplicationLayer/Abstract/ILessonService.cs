using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Abstract
{
    public interface ILessonService
    {
        Task<IEnumerable<LessonDto>> GetAllAsync();
        Task<LessonDto?> GetByIdAsync(int id);
        Task<LessonDto> CreateAsync(LessonAddDto dto);
        Task UpdateAsync(LessonUpdateDto dto);
        Task DeleteAsync(int id);

    }
}
