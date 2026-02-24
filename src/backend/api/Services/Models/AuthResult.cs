using CyberPortal.Api.DTOs.Auth;

namespace CyberPortal.Api.Services.Models;

public sealed class AuthResult
{
    public AuthResponse Response { get; set; } = new();

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime RefreshTokenExpiresAtUtc { get; set; }
}
