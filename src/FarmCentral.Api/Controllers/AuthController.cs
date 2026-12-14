using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FarmCentral.Api.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(InMemoryUserStore users, IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var user = users.FindByEmail(request.Email ?? string.Empty);
        if (user is null || !user.IsActive || !users.VerifyPassword(user, request.Password ?? string.Empty))
            return Unauthorized(new { message = "Invalid email or password." });

        var key = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
            return Problem("JWT signing key is not configured. Set Jwt:Key to a secret of at least 32 bytes.");

        var expires = DateTimeOffset.UtcNow.AddHours(1);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(configuration["Jwt:Issuer"] ?? "FarmCentral",
            configuration["Jwt:Audience"] ?? "FarmCentral.Api", claims, expires: expires.UtcDateTime, signingCredentials: credentials);
        var dto = new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.Role.ToString(), user.IsActive, user.CreatedAt, user.UpdatedAt);
        return Ok(new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), expires, dto));
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<UserDto> Me()
    {
        var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = users.GetById(id);
        return user is null ? NotFound() : Ok(user);
    }
}
