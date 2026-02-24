using CyberPortal.Api.DTOs.Auth;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services.Interfaces;
using CyberPortal.Api.Services.Models;
using Microsoft.AspNetCore.Identity;

namespace CyberPortal.Api.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var message = string.Join("; ", createResult.Errors.Select(x => x.Description));
            throw new InvalidOperationException(message);
        }

        return await BuildAuthResultAsync(user, request.RememberMe, cancellationToken);
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signInResult.Succeeded)
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        return await BuildAuthResultAsync(user, request.RememberMe, cancellationToken);
    }

    public async Task<AuthResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var tokenHash = _tokenService.ComputeSha256(refreshToken);
        var existingToken = await _refreshTokenRepository.GetActiveByHashAsync(tokenHash, cancellationToken);
        if (existingToken is null)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");
        }

        existingToken.IsRevoked = true;
        existingToken.RevokedAtUtc = DateTime.UtcNow;
        await _refreshTokenRepository.SaveChangesAsync(cancellationToken);

        return await BuildAuthResultAsync(existingToken.User, existingToken.RememberMe, cancellationToken);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var tokenHash = _tokenService.ComputeSha256(refreshToken);
        var existingToken = await _refreshTokenRepository.GetActiveByHashAsync(tokenHash, cancellationToken);
        if (existingToken is null)
        {
            return;
        }

        existingToken.IsRevoked = true;
        existingToken.RevokedAtUtc = DateTime.UtcNow;
        await _refreshTokenRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<AuthResult> BuildAuthResultAsync(
        ApplicationUser user,
        bool rememberMe,
        CancellationToken cancellationToken)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken(rememberMe);

        await _refreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshToken.TokenHash,
            ExpiresAtUtc = refreshToken.ExpiresAtUtc,
            IsRevoked = false,
            RememberMe = rememberMe
        }, cancellationToken);
        await _refreshTokenRepository.SaveChangesAsync(cancellationToken);

        return new AuthResult
        {
            Response = new AuthResponse
            {
                AccessToken = accessToken.Token,
                ExpiresAtUtc = accessToken.ExpiresAtUtc,
                Email = user.Email ?? string.Empty
            },
            RefreshToken = refreshToken.PlainTextToken,
            RefreshTokenExpiresAtUtc = refreshToken.ExpiresAtUtc
        };
    }
}
