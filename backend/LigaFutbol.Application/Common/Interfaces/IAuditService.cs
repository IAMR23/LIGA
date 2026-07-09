namespace LigaFutbol.Application.Common.Interfaces;

public interface IAuditService
{
    Task RegisterAsync(
        string tabla,
        Guid? registroId,
        string accion,
        object? valoresAnteriores = null,
        object? valoresNuevos = null,
        CancellationToken cancellationToken = default);
}

