using ApplicationLayer.Abstract;
using ApplicationLayer.Common;
using ApplicationLayer.DTO;
using CourseManagementSystem.DomainLayer.Interfaces;
using DomainLayer.Shared;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApplicationLayer.Concrate;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly JwtSettings _jwt;

    public AuthService(
        IUnitOfWork uow,
        IOptions<JwtSettings> jwtOpts)
    {
        _uow = uow;
        _jwt = jwtOpts.Value;
    }

    public async Task<AuthResponseDto> AuthenticateAsync(AuthRequestDto dto)
    {
        var user = (await _uow.Users.GetAllAsync())
                   .SingleOrDefault(u => u.Email == dto.Email && u.Status == DataStatus.Active);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Geçersiz e-posta veya parola.");

        var role = await _uow.Roles.GetByIdAsync(user.RoleId)
                   ?? throw new KeyNotFoundException($"Role id={user.RoleId} bulunamadı.");

        var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(ClaimTypes.Role, role.Name)
    };

        var key = Encoding.UTF8.GetBytes(_jwt.Key);
        var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
                        issuer: _jwt.Issuer,
                        audience: _jwt.Audience,
                        claims: claims,
                        expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiresMinutes),
                        signingCredentials: creds
                    );
        var access = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponseDto { AccessToken = access };
    }
}
