using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Reporte : AuditableEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Modulo { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}

