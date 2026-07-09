namespace LigaFutbol.Application.Auth.DTOs;

public sealed record LoginRequest(
    string UsuarioOCorreo,
    string Password,
    string? DeviceId,
    string? Platform);

public sealed record RegisterRequest(
    string NombreCompleto,
    string Email,
    string Username,
    string Password,
    string ConfirmPassword);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record LogoutRequest(string RefreshToken);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(
    string Token,
    string NewPassword,
    string ConfirmPassword);

