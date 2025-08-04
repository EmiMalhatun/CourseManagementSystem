namespace ApplicationLayer.DTO;

public class AuthRequestDto
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public class AuthResponseDto
{
    public string AccessToken { get; set; } = default!;
}
