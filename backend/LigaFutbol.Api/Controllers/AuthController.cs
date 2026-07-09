using LigaFutbol.Application.Auth.DTOs;
using LigaFutbol.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public Task<AuthResponse> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        return _authService.LoginAsync(request, cancellationToken);
    }

    [HttpPost("register")]
    public Task<AuthResponse> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        return _authService.RegisterAsync(request, cancellationToken);
    }

    [HttpPost("refresh-token")]
    public Task<AuthResponse> RefreshToken(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        return _authService.RefreshTokenAsync(request, cancellationToken);
    }

    [HttpPost("logout")]
    public Task<PublicMessageResponse> Logout(LogoutRequest request, CancellationToken cancellationToken)
    {
        return _authService.LogoutAsync(request, cancellationToken);
    }

    [HttpPost("forgot-password")]
    public Task<PublicMessageResponse> ForgotPassword(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        return _authService.ForgotPasswordAsync(request, cancellationToken);
    }

    [HttpPost("reset-password")]
    public Task<PublicMessageResponse> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        return _authService.ResetPasswordAsync(request, cancellationToken);
    }
}

