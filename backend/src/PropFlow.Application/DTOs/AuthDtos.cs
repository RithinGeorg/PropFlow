using System.ComponentModel.DataAnnotations;

namespace PropFlow.Application.DTOs;

using System.ComponentModel.DataAnnotations;

public sealed class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public sealed record LoginResponse(string AccessToken, string Email, string DisplayName);