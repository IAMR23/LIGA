namespace LigaFutbol.Domain.Entities;

public sealed class UsuarioTorneo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = default!;
    public Guid TorneoId { get; set; }
    public Torneo Torneo { get; set; } = default!;
    public string? RolContextual { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

