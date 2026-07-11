using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Pago : AuditableEntity
{
    public Guid? PartidoId { get; set; }
    public Partido? Partido { get; set; }
    public Guid? EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Estado { get; set; } = "PENDIENTE";
    public DateTime? PagadoAt { get; set; }
}

