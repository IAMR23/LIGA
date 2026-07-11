using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Jugador : AuditableEntity
{
    public Guid EquipoId { get; set; }
    public Equipo Equipo { get; set; } = default!;
    public Guid? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string? Documento { get; set; }
    public int? NumeroCamiseta { get; set; }
    public string? Posicion { get; set; }
    public bool Activo { get; set; } = true;
}

