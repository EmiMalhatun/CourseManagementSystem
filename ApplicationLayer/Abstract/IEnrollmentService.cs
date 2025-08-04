using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Abstract
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentDto>> GetAllAsync();
        Task<EnrollmentDto?> GetByIdAsync(int id);
        Task<EnrollmentDto> CreateAsync(EnrollmentAddDto dto);
        Task UpdateAsync(EnrollmentUpdateDto dto);
        Task DeleteAsync(int id);

    }
}
