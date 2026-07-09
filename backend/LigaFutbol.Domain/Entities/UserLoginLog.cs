namespace LigaFutbol.Domain.Entities;

public sealed class UserLoginLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? UsuarioId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public bool Success { get; set; }
    public string? FailureReason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? DeviceId { get; set; }
    public string? Platform { get; set; }
    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
}

