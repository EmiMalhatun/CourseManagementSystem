using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Abstract
{
    public interface IAssignmentService
    {
        Task<IEnumerable<AssignmentDto>> GetAllAsync();
        Task<AssignmentDto?> GetByIdAsync(int id);
        Task<AssignmentDto> CreateAsync(AssignmentAddDto dto);
        Task UpdateAsync(AssignmentUpdateDto dto);
        Task DeleteAsync(int id);

    }
}
