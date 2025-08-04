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
    public class LessonService : ILessonService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public LessonService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<LessonDto> CreateAsync(LessonAddDto dto)
        {
            var lesson = _mapper.Map<Lesson>(dto);
            await _uow.Lessones.AddAsync(lesson);
            await _uow.CommitAsync();
            return _mapper.Map<LessonDto>(lesson);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Lessones.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException();
            _uow.Lessones.Remove(existing);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<LessonDto>> GetAllAsync()
        {
            var lessones = await _uow.Roles.GetAllAsync();
            return _mapper.Map<IEnumerable<LessonDto>>(lessones);
        }

        public async Task<LessonDto?> GetByIdAsync(int id)
        {
            var lesson = await _uow.Lessones.GetByIdAsync(id);
            return lesson == null ? null : _mapper.Map<LessonDto>(lesson);
        }

        public async Task UpdateAsync(LessonUpdateDto dto)
        {
            var existing = await _uow.Lessones.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException($"Role with id={dto.Id} not found");
            _mapper.Map(dto, existing);
            _uow.Lessones.Update(existing);
            await _uow.CommitAsync();
        }
    }
}
