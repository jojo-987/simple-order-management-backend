using Microsoft.AspNetCore.Mvc;
using simple_order_management_backend.Utils;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly string _secretKey = Environment.GetEnvironmentVariable("JwtSettings__SecretKey") ?? "";

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (request.Username == "admin" && request.Password == "password")
        {
            var token = JwtHelper.GenerateToken(request.Username, _secretKey);
            return Ok(new { token });
        }
        return Unauthorized();
    }
}

public class LoginRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}
