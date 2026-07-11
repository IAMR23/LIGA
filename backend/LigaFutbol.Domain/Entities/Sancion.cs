using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Sancion : AuditableEntity
{
    public Guid? JugadorId { get; set; }
    public Jugador? Jugador { get; set; }
    public Guid? EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    public Guid? PartidoId { get; set; }
    public Partido? Partido { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public int FechasSuspension { get; set; }
    public bool Activa { get; set; } = true;
}

