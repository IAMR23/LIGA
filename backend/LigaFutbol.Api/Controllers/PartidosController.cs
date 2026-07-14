using LigaFutbol.Application.Common.Exceptions;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record PartidoRequest(Guid TorneoId, Guid EquipoLocalId, Guid EquipoVisitanteId, DateTime FechaProgramada, string? Cancha);
public sealed record CambiarEstadoPartidoRequest(string Estado, string? Observacion);

[ApiController]
[Route("api/partidos")]
[Authorize]
public sealed class PartidosController : ControllerBase
{
    private static readonly HashSet<string> EstadosPermitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        EstadoPartido.Programado,
        EstadoPartido.EnCurso,
        EstadoPartido.PendienteActa,
        EstadoPartido.Cerrado,
        EstadoPartido.Observado,
        EstadoPartido.Corregido,
        EstadoPartido.Cancelado
    };

    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public PartidosController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var partidos = await _dbContext.Partidos
            .AsNoTracking()
            .Include(x => x.Torneo)
            .Include(x => x.EquipoLocal)
            .Include(x => x.EquipoVisitante)
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.FechaProgramada)
            .ToListAsync(cancellationToken);
        return Ok(partidos);
    }

    [HttpPost]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Create(PartidoRequest request, CancellationToken cancellationToken)
    {
        if (request.EquipoLocalId == request.EquipoVisitanteId)
        {
            throw new AppException("El equipo local y visitante deben ser diferentes");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var partido = new Partido
            {
                TorneoId = request.TorneoId,
                EquipoLocalId = request.EquipoLocalId,
                EquipoVisitanteId = request.EquipoVisitanteId,
                FechaProgramada = request.FechaProgramada,
                Cancha = request.Cancha
            };
            _dbContext.Partidos.Add(partido);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("partidos", partido.Id, AuditAction.Create, valoresNuevos: partido, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(partido);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Update(Guid id, PartidoRequest request, CancellationToken cancellationToken)
    {
        if (request.EquipoLocalId == request.EquipoVisitanteId)
        {
            throw new AppException("El equipo local y visitante deben ser diferentes");
        }

        var partido = await _dbContext.Partidos.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (partido is null) return NotFound();
        if (partido.Estado == EstadoPartido.Cerrado)
        {
            throw new AppException("Un partido cerrado no puede editarse directamente");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var before = new { partido.TorneoId, partido.EquipoLocalId, partido.EquipoVisitanteId, partido.FechaProgramada, partido.Cancha };
            partido.TorneoId = request.TorneoId;
            partido.EquipoLocalId = request.EquipoLocalId;
            partido.EquipoVisitanteId = request.EquipoVisitanteId;
            partido.FechaProgramada = request.FechaProgramada;
            partido.Cancha = request.Cancha?.Trim();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("partidos", partido.Id, AuditAction.Update, before, partido, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(partido);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var partido = await _dbContext.Partidos.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (partido is null) return NotFound();
        if (partido.Estado == EstadoPartido.Cerrado)
        {
            throw new AppException("Un partido cerrado no puede eliminarse");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            partido.IsDeleted = true;
            partido.DeletedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("partidos", partido.Id, AuditAction.Delete, valoresAnteriores: partido, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return NoContent();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPost("{id:guid}/estado")]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN,ARBITRO")]
    public async Task<IActionResult> CambiarEstado(Guid id, CambiarEstadoPartidoRequest request, CancellationToken cancellationToken)
    {
        var partido = await _dbContext.Partidos.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (partido is null) return NotFound();

        var estado = request.Estado?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!EstadosPermitidos.Contains(estado))
        {
            throw new AppException("El estado del partido no es valido");
        }
        if (!User.IsInRole("SUPER_USUARIO") && !User.IsInRole("ADMIN") &&
            estado is not EstadoPartido.EnCurso and not EstadoPartido.PendienteActa and not EstadoPartido.Cerrado and not EstadoPartido.Observado)
        {
            return Forbid();
        }
        if (partido.Estado == EstadoPartido.Cerrado && estado != EstadoPartido.Cerrado && !User.IsInRole("SUPER_USUARIO"))
        {
            throw new AppException("Solo el SUPER_USUARIO puede reabrir un partido cerrado");
        }

        var before = new { partido.Estado, partido.Observacion };
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            partido.Estado = estado;
            partido.Observacion = string.IsNullOrWhiteSpace(request.Observacion) ? null : request.Observacion.Trim();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("partidos", partido.Id, AuditAction.Update, before, new { partido.Estado, partido.Observacion }, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(partido);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
