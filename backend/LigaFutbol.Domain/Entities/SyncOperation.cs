namespace LigaFutbol.Domain.Entities;

public sealed class SyncOperation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string Entidad { get; set; } = string.Empty;
    public Guid? EntidadId { get; set; }
    public string Operacion { get; set; } = string.Empty;
    public string Payload { get; set; } = "{}";
    public string Estado { get; set; } = "PENDIENTE";
    public string? Error { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SyncedAt { get; set; }
}

