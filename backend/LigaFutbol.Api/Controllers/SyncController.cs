using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record SyncPushRequest(string DeviceId, IReadOnlyCollection<SyncOperationItem> Operaciones);
public sealed record SyncOperationItem(string Entidad, Guid? EntidadId, string Operacion, object Payload);
public sealed record ResolverConflictoRequest(string Resolucion);

[ApiController]
[Route("api/sync")]
[Authorize]
public sealed class SyncController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public SyncController(LigaFutbolDbContext dbContext, ICurrentUserService currentUserService, IAuditService auditService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    [HttpPost("push")]
    public async Task<IActionResult> Push(SyncPushRequest request, CancellationToken cancellationToken)
    {
        foreach (var item in request.Operaciones)
        {
            _dbContext.SyncOperations.Add(new SyncOperation
            {
                UsuarioId = _currentUserService.UserId ?? Guid.Empty,
                DeviceId = request.DeviceId,
                Entidad = item.Entidad,
                EntidadId = item.EntidadId,
                Operacion = item.Operacion,
                Payload = LigaFutbolDbContext.ToJson(item.Payload),
                Estado = "PENDIENTE"
            });
        }

        _dbContext.SyncLogs.Add(new SyncLog
        {
            UsuarioId = _currentUserService.UserId,
            DeviceId = request.DeviceId,
            TotalOperaciones = request.Operaciones.Count,
            Exitosas = 0,
            Fallidas = 0,
            Conflictos = 0
        });
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _auditService.RegisterAsync("sync_operations", null, AuditAction.Sync, valoresNuevos: request, cancellationToken: cancellationToken);
        return Ok(new { success = true, pendientes = request.Operaciones.Count });
    }

    [HttpGet("pull")]
    public IActionResult Pull()
    {
        return Ok(new { serverTime = DateTime.UtcNow });
    }

    [HttpGet("conflictos")]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Conflictos(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.SyncConflicts.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken));
    }

    [HttpPost("conflictos/{id:guid}/resolver")]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Resolver(Guid id, ResolverConflictoRequest request, CancellationToken cancellationToken)
    {
        var conflict = await _dbContext.SyncConflicts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (conflict is null) return NotFound();
        conflict.Estado = "RESUELTO";
        conflict.Resolucion = request.Resolucion;
        conflict.ResueltoPor = _currentUserService.UserId;
        conflict.ResueltoAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(conflict);
    }
}

