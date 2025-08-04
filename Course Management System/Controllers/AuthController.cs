using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Course_Management_System.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequestDto dto)
    {
        var res = await _auth.AuthenticateAsync(dto);
        return Ok(res);
    }
}