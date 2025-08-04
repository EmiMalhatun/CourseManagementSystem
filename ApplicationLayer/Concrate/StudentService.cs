using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using AutoMapper;
using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ApplicationLayer.Concrate
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public StudentService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<StudentDto> CreateAsync(StudentAddDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            await _uow.Students.AddAsync(student);
            await _uow.CommitAsync();
            return _mapper.Map<StudentDto>(student);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Students.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException();
            _uow.Students.Remove(existing);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await _uow.Students.GetAllAsync();
            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _uow.Students.GetByIdAsync(id);
            return student == null ? null : _mapper.Map<StudentDto>(student);
        }

        public async Task UpdateAsync(StudentUpdateDto dto)
        {
            var existing = await _uow.Students.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException();
            _mapper.Map(dto, existing);
            _uow.Students.Update(existing);
            await _uow.CommitAsync();
        }
    }
}
