using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Torneo : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
    public bool Activo { get; set; } = true;
}

