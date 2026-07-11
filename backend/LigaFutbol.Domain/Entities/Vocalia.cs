using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Vocalia : AuditableEntity
{
    public Guid PartidoId { get; set; }
    public Partido Partido { get; set; } = default!;
    public Guid? VocalUsuarioId { get; set; }
    public Usuario? VocalUsuario { get; set; }
    public string? Observaciones { get; set; }
    public bool Firmada { get; set; }
    public DateTime? FirmadaAt { get; set; }
    public bool Cerrada { get; set; }
    public DateTime? CerradaAt { get; set; }
}

