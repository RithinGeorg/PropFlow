using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PropFlow.Application.DTOs;

namespace PropFlow.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        // Demo login only. In production, use ASP.NET Core Identity, Auth0, Azure AD B2C, Cognito, etc.
        if (!string.Equals(request.Email, "demo@propflow.local", StringComparison.OrdinalIgnoreCase) || request.Password != "Password123!")
            return Unauthorized(new { message = "Invalid email or password." });

        var token = CreateJwtToken(request.Email);
        return Ok(new LoginResponse(token, request.Email, "Demo Property Manager"));
    }

    private string CreateJwtToken(string email)
    {
        var issuer = _configuration["Jwt:Issuer"] ?? "PropFlow.Api";
        var audience = _configuration["Jwt:Audience"] ?? "PropFlow.Vue";
        var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is missing.");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Name, "Demo Property Manager"),
            new Claim(ClaimTypes.Role, "PropertyManager")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
