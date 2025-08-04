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
    public class InstructorService : IInstructorService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public InstructorService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InstructorDto>> GetAllAsync()
        {
            var instructors = await _uow.Instructors.GetAllAsync();
            return _mapper.Map<IEnumerable<InstructorDto>>(instructors);
        }

        public async Task<InstructorDto?> GetByIdAsync(int id)
        {
            var instructor = await _uow.Instructors.GetByIdAsync(id);
            return instructor == null ? null : _mapper.Map<InstructorDto>(instructor);
        }

        public async Task<InstructorDto> CreateAsync(InstructorAddDto dto)
        {
            var instructor = _mapper.Map<Instructor>(dto);
            await _uow.Instructors.AddAsync(instructor);
            await _uow.CommitAsync();
            return _mapper.Map<InstructorDto>(instructor);
        }

        public async Task UpdateAsync(InstructorUpdateDto dto)
        {
            var existing = await _uow.Instructors.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException();
            _mapper.Map(dto, existing);
            _uow.Instructors.Update(existing);
            await _uow.CommitAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Instructors.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException();
            _uow.Instructors.Remove(existing);
            await _uow.CommitAsync();
        }
    }
}
