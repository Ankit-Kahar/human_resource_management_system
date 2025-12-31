using HRMS.Application.DTOs.Auth;
using HRMS.Application.Interfaces.Services;
using HRMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IJwtTokenService _jwt;

    public AuthController(AppDbContext context, IJwtTokenService jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == request.Email && x.IsActive);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid credentials");
        }

        var token = _jwt.GenerateToken(user);

        //Console.WriteLine($"LOGIN ATTEMPT: {request.Email}");

        return Ok(new { token });
    }


    //[HttpGet("generate-hash")]
    //public IActionResult GenerateHash()
    //{
    //    var hash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
    //    return Ok(hash);
    //}

}
