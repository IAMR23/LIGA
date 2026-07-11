using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class PartidoEvento : AuditableEntity
{
    public Guid PartidoId { get; set; }
    public Partido Partido { get; set; } = default!;
    public Guid? EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    public Guid? JugadorId { get; set; }
    public Jugador? Jugador { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public int Minuto { get; set; }
    public string? Descripcion { get; set; }
}

