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
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public EnrollmentService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<EnrollmentDto> CreateAsync(EnrollmentAddDto dto)
        {
            var enrollment = _mapper.Map<Enrollment>(dto);
            await _uow.Enrollments.AddAsync(enrollment);
            await _uow.CommitAsync();
            return _mapper.Map<EnrollmentDto>(enrollment);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Enrollments.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException();
            _uow.Enrollments.Remove(existing);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var enrollment = await _uow.Enrollments.GetAllAsync();
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollment);
        }

        public async Task<EnrollmentDto?> GetByIdAsync(int id)
        {
            var enrollment = await _uow.Enrollments.GetByIdAsync(id);
            return enrollment == null ? null : _mapper.Map<EnrollmentDto>(enrollment);
        }

        public async Task UpdateAsync(EnrollmentUpdateDto dto)
        {
            var existing = await _uow.Enrollments.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException();
            _mapper.Map(dto, existing);
            _uow.Enrollments.Update(existing);
            await _uow.CommitAsync();
        }
    }
}
