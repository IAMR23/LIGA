namespace LigaFutbol.Domain.Entities;

public sealed class SyncLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? UsuarioId { get; set; }
    public string? DeviceId { get; set; }
    public int TotalOperaciones { get; set; }
    public int Exitosas { get; set; }
    public int Fallidas { get; set; }
    public int Conflictos { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

