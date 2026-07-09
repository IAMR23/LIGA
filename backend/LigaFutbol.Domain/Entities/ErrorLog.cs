namespace LigaFutbol.Domain.Entities;

public sealed class ErrorLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TraceId { get; set; } = string.Empty;
    public Guid? UsuarioId { get; set; }
    public string? Endpoint { get; set; }
    public string? MetodoHttp { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public string? Detalle { get; set; }
    public string? StackTrace { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

