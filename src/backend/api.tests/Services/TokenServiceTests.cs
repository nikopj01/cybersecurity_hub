using CyberPortal.Api.Models;
using CyberPortal.Api.Services;
using CyberPortal.Api.Settings;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace CyberPortal.Api.Tests.Services;

public class TokenServiceTests
{
    [Fact]
    public void GenerateAccessToken_Should_Return_Jwt_And_Expiry()
    {
        var jwtSettings = Options.Create(new JwtSettings
        {
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            SecretKey = "0123456789ABCDEF0123456789ABCDEF",
            AccessTokenMinutes = 10
        });

        var tokenService = new TokenService(jwtSettings);
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "analyst@test.com"
        };

        var result = tokenService.GenerateAccessToken(user);

        result.Token.Should().NotBeNullOrWhiteSpace();
        result.ExpiresAtUtc.Should().BeAfter(DateTime.UtcNow);
    }
}
