namespace LigaFutbol.Domain.Entities;

public sealed class SyncConflict
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SyncOperationId { get; set; }
    public SyncOperation SyncOperation { get; set; } = default!;
    public string Entidad { get; set; } = string.Empty;
    public Guid EntidadId { get; set; }
    public string DatosServidor { get; set; } = "{}";
    public string DatosCliente { get; set; } = "{}";
    public string Estado { get; set; } = "PENDIENTE";
    public string? Resolucion { get; set; }
    public Guid? ResueltoPor { get; set; }
    public DateTime? ResueltoAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

