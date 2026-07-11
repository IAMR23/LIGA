namespace LigaFutbol.Domain.Entities;

public sealed class ReporteEjecucion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReporteId { get; set; }
    public Reporte Reporte { get; set; } = default!;
    public Guid UsuarioId { get; set; }
    public string Formato { get; set; } = string.Empty;
    public string Filtros { get; set; } = "{}";
    public string? ArchivoUrl { get; set; }
    public string Estado { get; set; } = "EXITOSA";
    public string? Error { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

