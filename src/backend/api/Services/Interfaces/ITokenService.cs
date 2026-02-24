using CyberPortal.Api.Models;

namespace CyberPortal.Api.Services.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(ApplicationUser user);

    (string PlainTextToken, string TokenHash, DateTime ExpiresAtUtc) GenerateRefreshToken(bool rememberMe);

    string ComputeSha256(string value);
}
