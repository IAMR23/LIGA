using LigaFutbol.Domain.Common;
using LigaFutbol.Domain.Enums;

namespace LigaFutbol.Domain.Entities;

public sealed class Partido : AuditableEntity
{
    public Guid TorneoId { get; set; }
    public Torneo Torneo { get; set; } = default!;
    public Guid EquipoLocalId { get; set; }
    public Equipo EquipoLocal { get; set; } = default!;
    public Guid EquipoVisitanteId { get; set; }
    public Equipo EquipoVisitante { get; set; } = default!;
    public DateTime FechaProgramada { get; set; }
    public string? Cancha { get; set; }
    public string Estado { get; set; } = EstadoPartido.Programado;
    public int GolesLocal { get; set; }
    public int GolesVisitante { get; set; }
    public string? Observacion { get; set; }
}

