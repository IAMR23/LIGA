using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record EquipoRequest(Guid TorneoId, string Nombre, string? Siglas, string? ColorPrincipal, bool Activo = true);

[ApiController]
[Route("api/equipos")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,DELEGADO,ARBITRO")]
public sealed class EquiposController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public EquiposController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var equipos = await _dbContext.Equipos.AsNoTracking().Include(x => x.Torneo).Where(x => !x.IsDeleted).OrderBy(x => x.Nombre).ToListAsync(cancellationToken);
        return Ok(equipos);
    }

    [HttpPost]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Create(EquipoRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var equipo = new Equipo { TorneoId = request.TorneoId, Nombre = request.Nombre, Siglas = request.Siglas, ColorPrincipal = request.ColorPrincipal, Activo = request.Activo };
            _dbContext.Equipos.Add(equipo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("equipos", equipo.Id, AuditAction.Create, valoresNuevos: equipo, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = equipo.Id }, equipo);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Update(Guid id, EquipoRequest request, CancellationToken cancellationToken)
    {
        var equipo = await _dbContext.Equipos.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (equipo is null) return NotFound();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var before = new { equipo.TorneoId, equipo.Nombre, equipo.Siglas, equipo.ColorPrincipal, equipo.Activo };
            equipo.TorneoId = request.TorneoId;
            equipo.Nombre = request.Nombre.Trim();
            equipo.Siglas = request.Siglas?.Trim();
            equipo.ColorPrincipal = request.ColorPrincipal;
            equipo.Activo = request.Activo;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("equipos", equipo.Id, AuditAction.Update, before, equipo, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(equipo);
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
        var equipo = await _dbContext.Equipos.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (equipo is null) return NotFound();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            equipo.IsDeleted = true;
            equipo.DeletedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("equipos", equipo.Id, AuditAction.Delete, valoresAnteriores: equipo, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return NoContent();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
