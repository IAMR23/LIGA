namespace LigaFutbol.Domain.Entities;

public sealed class PartidoEventoCorreccion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PartidoEventoId { get; set; }
    public PartidoEvento PartidoEvento { get; set; } = default!;
    public Guid CorregidoPor { get; set; }
    public string ValoresAnteriores { get; set; } = "{}";
    public string ValoresNuevos { get; set; } = "{}";
    public string Motivo { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

