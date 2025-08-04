using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using AutoMapper;
using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;

namespace ApplicationLayer.Concrate;
public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _uow.Users.GetAllAsync();
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _uow.Users.GetByIdAsync(id);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateAsync(UserAddDto dto)
    {
        var user = _mapper.Map<User>(dto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        await _uow.Users.AddAsync(user);
        await _uow.CommitAsync();
        return _mapper.Map<UserDto>(user);
    }

    public async Task UpdateAsync(UserUpdateDto dto)
    {
        var existing = await _uow.Users.GetByIdAsync(dto.Id);
        if (existing == null) throw new KeyNotFoundException();
        _mapper.Map(dto, existing);
        _uow.Users.Update(existing);
        await _uow.CommitAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.Users.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException();
        _uow.Users.Remove(existing);
        await _uow.CommitAsync();
    }
}
