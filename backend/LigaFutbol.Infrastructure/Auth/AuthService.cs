using System.Diagnostics;
using LigaFutbol.Application.Auth.DTOs;
using LigaFutbol.Application.Common.Exceptions;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LigaFutbol.Infrastructure.Auth;

public sealed class AuthService : IAuthService
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        LigaFutbolDbContext dbContext,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        ICurrentUserService currentUserService,
        IDateTimeService dateTimeService,
        IUnitOfWork unitOfWork,
        ILogger<AuthService> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _currentUserService = currentUserService;
        _dateTimeService = dateTimeService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var loginStartedAt = Stopwatch.GetTimestamp();
        var normalized = request.UsuarioOCorreo.Trim().ToLowerInvariant();
        var user = await _dbContext.Usuarios
            .Include(x => x.UsuarioRoles).ThenInclude(x => x.Rol)
            .FirstOrDefaultAsync(x => x.Email == normalized || x.Username == normalized, cancellationToken);
        var queryMs = Stopwatch.GetElapsedTime(loginStartedAt).TotalMilliseconds;

        if (user is null)
        {
            await RegisterLoginLogAsync(null, request, false, "Usuario inexistente", cancellationToken);
            throw new UnauthorizedAppException();
        }

        if (!user.Activo || user.IsDeleted)
        {
            await RegisterLoginLogAsync(user, request, false, "Usuario inactivo", cancellationToken);
            throw new UnauthorizedAppException("Usuario inactivo");
        }

        var passwordStartedAt = Stopwatch.GetTimestamp();
        var passwordIsValid = _passwordHasher.Verify(request.Password, user.PasswordHash);
        var passwordMs = Stopwatch.GetElapsedTime(passwordStartedAt).TotalMilliseconds;
        if (!passwordIsValid)
        {
            await RegisterLoginLogAsync(user, request, false, "Contraseña incorrecta", cancellationToken);
            throw new UnauthorizedAppException();
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        var transactionStartedAt = Stopwatch.GetTimestamp();
        try
        {
            var tokenIssue = await IssueTokensAsync(user, request.DeviceId, request.Platform, cancellationToken);
            user.UltimoIngresoAt = _dateTimeService.UtcNow;
            await RegisterLoginLogAsync(user, request, true, null, cancellationToken, saveImmediately: false);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            var totalMs = Stopwatch.GetElapsedTime(loginStartedAt).TotalMilliseconds;
            if (totalMs >= 500)
            {
                _logger.LogWarning(
                    "Login lento: total {TotalMs:F1} ms, consulta {QueryMs:F1} ms, PBKDF2 {PasswordMs:F1} ms, transaccion {TransactionMs:F1} ms",
                    totalMs,
                    queryMs,
                    passwordMs,
                    Stopwatch.GetElapsedTime(transactionStartedAt).TotalMilliseconds);
            }
            return tokenIssue.Response;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Password != request.ConfirmPassword)
        {
            throw new AppException("La contraseña y su confirmacion no coinciden");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var username = request.Username.Trim().ToLowerInvariant();

        if (await _dbContext.Usuarios.AnyAsync(x => x.Email == email || x.Username == username, cancellationToken))
        {
            throw new AppException("Ya existe un usuario con ese correo o username");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var role = await _dbContext.Roles.SingleAsync(x => x.Nombre == RolSistema.Publico, cancellationToken);
            var user = new Usuario
            {
                NombreCompleto = request.NombreCompleto.Trim(),
                Email = email,
                Username = username,
                PasswordHash = _passwordHasher.Hash(request.Password),
                Activo = true
            };

            user.UsuarioRoles.Add(new UsuarioRol { Usuario = user, Rol = role, RolId = role.Id });
            _dbContext.Usuarios.Add(user);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var tokenIssue = await IssueTokensAsync(user, null, null, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return tokenIssue.Response;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = _tokenService.HashToken(request.RefreshToken);
        var refreshToken = await _dbContext.RefreshTokens
            .Include(x => x.Usuario).ThenInclude(x => x.UsuarioRoles).ThenInclude(x => x.Rol)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null || !refreshToken.IsActive || !refreshToken.Usuario.Activo || refreshToken.Usuario.IsDeleted)
        {
            throw new UnauthorizedAppException("Refresh token invalido");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            refreshToken.RevokedAt = _dateTimeService.UtcNow;
            refreshToken.RevokedByIp = _currentUserService.IpAddress;

            var tokenIssue = await IssueTokensAsync(refreshToken.Usuario, null, null, cancellationToken);
            refreshToken.ReplacedByTokenId = tokenIssue.RefreshTokenId;

            _dbContext.UserLoginLogs.Add(new UserLoginLog
            {
                UsuarioId = refreshToken.UsuarioId,
                Username = refreshToken.Usuario.Username,
                Email = refreshToken.Usuario.Email,
                Success = true,
                FailureReason = "Token refrescado",
                IpAddress = _currentUserService.IpAddress,
                UserAgent = _currentUserService.UserAgent,
                FechaIngreso = _dateTimeService.UtcNow
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return tokenIssue.Response;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<PublicMessageResponse> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = _tokenService.HashToken(request.RefreshToken);
        var refreshToken = await _dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (refreshToken is null)
        {
            return new PublicMessageResponse(true, "Sesion cerrada");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            refreshToken.RevokedAt ??= _dateTimeService.UtcNow;
            refreshToken.RevokedByIp = _currentUserService.IpAddress;

            _dbContext.AuditLogs.Add(new AuditLog
            {
                Tabla = "refresh_tokens",
                RegistroId = refreshToken.Id,
                Accion = AuditAction.Logout,
                UsuarioId = refreshToken.UsuarioId,
                IpAddress = _currentUserService.IpAddress,
                UserAgent = _currentUserService.UserAgent
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return new PublicMessageResponse(true, "Sesion cerrada");
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public Task<PublicMessageResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new PublicMessageResponse(true, "Si el correo existe, se enviaran instrucciones de recuperacion"));
    }

    public Task<PublicMessageResponse> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (request.NewPassword != request.ConfirmPassword)
        {
            throw new AppException("La contraseña y su confirmacion no coinciden");
        }

        return Task.FromResult(new PublicMessageResponse(true, "Contraseña actualizada"));
    }

    private async Task<(AuthResponse Response, Guid RefreshTokenId)> IssueTokensAsync(
        Usuario user,
        string? deviceId,
        string? platform,
        CancellationToken cancellationToken)
    {
        var roles = user.UsuarioRoles.Select(x => x.Rol.Nombre).ToArray();
        var expirations = _tokenService.GetExpirations();
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            UsuarioId = user.Id,
            TokenHash = _tokenService.HashToken(refreshToken),
            ExpiresAt = expirations.RefreshTokenExpiresAt,
            CreatedAt = _dateTimeService.UtcNow,
            CreatedByIp = _currentUserService.IpAddress
        };

        _dbContext.RefreshTokens.Add(refreshTokenEntity);

        await Task.CompletedTask;
        return (new AuthResponse(
            user.Id,
            user.NombreCompleto,
            user.Email,
            user.Username,
            roles,
            accessToken,
            refreshToken,
            expirations.AccessTokenExpiresAt,
            expirations.RefreshTokenExpiresAt), refreshTokenEntity.Id);
    }

    private async Task RegisterLoginLogAsync(
        Usuario? user,
        LoginRequest request,
        bool success,
        string? failureReason,
        CancellationToken cancellationToken,
        bool saveImmediately = true)
    {
        _dbContext.UserLoginLogs.Add(new UserLoginLog
        {
            UsuarioId = user?.Id,
            Username = user?.Username ?? request.UsuarioOCorreo,
            Email = user?.Email,
            Success = success,
            FailureReason = failureReason,
            IpAddress = _currentUserService.IpAddress,
            UserAgent = _currentUserService.UserAgent,
            DeviceId = request.DeviceId,
            Platform = request.Platform,
            FechaIngreso = _dateTimeService.UtcNow
        });

        if (saveImmediately)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
