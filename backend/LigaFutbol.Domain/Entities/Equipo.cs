using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Equipo : AuditableEntity
{
    public Guid TorneoId { get; set; }
    public Torneo Torneo { get; set; } = default!;
    public string Nombre { get; set; } = string.Empty;
    public string? Siglas { get; set; }
    public string? ColorPrincipal { get; set; }
    public bool Activo { get; set; } = true;
}

