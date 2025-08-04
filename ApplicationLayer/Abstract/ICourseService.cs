using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Abstract
{
    public interface ICourseService
    {

        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIdAsync(int id);
        Task<CourseDto> CreateAsync(CourseAddDto dto);
        Task UpdateAsync(CourseUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
