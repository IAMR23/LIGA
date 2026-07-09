using System.Text.Json;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Infrastructure.Persistence;

namespace LigaFutbol.Infrastructure.Audit;

public sealed class AuditService : IAuditService
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public AuditService(LigaFutbolDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task RegisterAsync(
        string tabla,
        Guid? registroId,
        string accion,
        object? valoresAnteriores = null,
        object? valoresNuevos = null,
        CancellationToken cancellationToken = default)
    {
        _dbContext.AuditLogs.Add(new AuditLog
        {
            Tabla = tabla,
            RegistroId = registroId,
            Accion = accion,
            ValoresAnteriores = valoresAnteriores is null ? null : JsonSerializer.Serialize(valoresAnteriores),
            ValoresNuevos = valoresNuevos is null ? null : JsonSerializer.Serialize(valoresNuevos),
            UsuarioId = _currentUserService.UserId,
            IpAddress = _currentUserService.IpAddress,
            UserAgent = _currentUserService.UserAgent
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

