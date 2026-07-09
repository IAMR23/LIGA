namespace LigaFutbol.Application.Auth.DTOs;

public sealed record AuthResponse(
    Guid UsuarioId,
    string NombreCompleto,
    string Email,
    string Username,
    IReadOnlyCollection<string> Roles,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    DateTime RefreshTokenExpiresAt);

public sealed record TokenExpirationDto(
    DateTime AccessTokenExpiresAt,
    DateTime RefreshTokenExpiresAt);

public sealed record PublicMessageResponse(bool Success, string Message);

