using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using AutoMapper;
using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;

namespace ApplicationLayer.Concrate
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CourseService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CourseDto> CreateAsync(CourseAddDto dto)
        {
            var course = _mapper.Map<Course>(dto);
            await _uow.Courses.AddAsync(course);
            await _uow.CommitAsync();
            return _mapper.Map<CourseDto>(course);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Courses.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException();
            _uow.Courses.Remove(existing);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _uow.Courses.GetAllAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            var course = await _uow.Courses.GetByIdAsync(id);
            return course == null ? null : _mapper.Map<CourseDto>(course);
        }

        public async Task UpdateAsync(CourseUpdateDto dto)
        {
            var existing = await _uow.Courses.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException();
            _mapper.Map(dto, existing);
            _uow.Courses.Update(existing);
            await _uow.CommitAsync();
        }
    }
}
