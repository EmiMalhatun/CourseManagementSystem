using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using AutoMapper;
using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Concrate
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public AssignmentService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<AssignmentDto> CreateAsync(AssignmentAddDto dto)
        {
            var assignment = _mapper.Map<Assignment>(dto);
            await _uow.Assignments.AddAsync(assignment);
            await _uow.CommitAsync();
            return _mapper.Map<AssignmentDto>(assignment);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Assignments.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException();
            _uow.Assignments.Remove(existing);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<AssignmentDto>> GetAllAsync()
        {
            var assigments = await _uow.Assignments.GetAllAsync();
            return _mapper.Map<IEnumerable<AssignmentDto>>(assigments);
        }

        public async Task<AssignmentDto?> GetByIdAsync(int id)
        {
            var assignment = await _uow.Assignments.GetByIdAsync(id);
            return assignment == null ? null : _mapper.Map<AssignmentDto>(assignment);
        }

        public async Task UpdateAsync(AssignmentUpdateDto dto)
        {
            var existing = await _uow.Assignments.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException();
            _mapper.Map(dto, existing);
            _uow.Assignments.Update(existing);
            await _uow.CommitAsync();
        }
    }
}
