using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using AutoMapper;
using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;

namespace ApplicationLayer.Concrate
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public RoleService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleDto>> GetAllAsync()
        {
            var roles = await _uow.Roles.GetAllAsync();
            return _mapper.Map<IEnumerable<RoleDto>>(roles);
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            var role = await _uow.Roles.GetByIdAsync(id);
            return role == null ? null : _mapper.Map<RoleDto>(role);
        }

        public async Task<RoleDto> CreateAsync(RoleAddDto dto)
        {
            var role = _mapper.Map<Role>(dto);
            await _uow.Roles.AddAsync(role);
            await _uow.CommitAsync();
            return _mapper.Map<RoleDto>(role);
        }

        public async Task UpdateAsync(RoleUpdateDto dto)
        {
            var existing = await _uow.Roles.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException($"Role with id={dto.Id} not found");
            _mapper.Map(dto, existing);
            _uow.Roles.Update(existing);
            await _uow.CommitAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Roles.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException($"Role with id={id} not found");
            _uow.Roles.Remove(existing);
            await _uow.CommitAsync();
        }
    }
}
