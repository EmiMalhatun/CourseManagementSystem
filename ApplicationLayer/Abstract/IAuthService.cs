using ApplicationLayer.DTO;


namespace ApplicationLayer.Abstract
{
    public interface IAuthService
    {
        //Task<User> AuthenticateAsync(string email, string password);
        //Task<string> GenerateJwtTokenAsync(User user);
        //Task<User> RegisterAsync(User user, string password);
        Task<AuthResponseDto> AuthenticateAsync(AuthRequestDto dto);

    }
}
