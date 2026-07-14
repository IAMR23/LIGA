using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record TorneoRequest(string Nombre, string? Descripcion, DateOnly FechaInicio, DateOnly? FechaFin, bool Activo = true);

[ApiController]
[Route("api/torneos")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN")]
public sealed class TorneosController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public TorneosController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Torneos.AsNoTracking().Where(x => !x.IsDeleted).OrderBy(x => x.Nombre).ToListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var torneo = await _dbContext.Torneos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        return torneo is null ? NotFound() : Ok(torneo);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TorneoRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var torneo = new Torneo
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaFin,
                Activo = request.Activo
            };
            _dbContext.Torneos.Add(torneo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("torneos", torneo.Id, AuditAction.Create, valoresNuevos: torneo, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = torneo.Id }, torneo);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, TorneoRequest request, CancellationToken cancellationToken)
    {
        var torneo = await _dbContext.Torneos.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (torneo is null) return NotFound();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var before = new { torneo.Nombre, torneo.Descripcion, torneo.FechaInicio, torneo.FechaFin, torneo.Activo };
            torneo.Nombre = request.Nombre;
            torneo.Descripcion = request.Descripcion;
            torneo.FechaInicio = request.FechaInicio;
            torneo.FechaFin = request.FechaFin;
            torneo.Activo = request.Activo;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("torneos", torneo.Id, AuditAction.Update, before, torneo, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(torneo);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var torneo = await _dbContext.Torneos.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (torneo is null) return NotFound();

        torneo.IsDeleted = true;
        torneo.DeletedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _auditService.RegisterAsync("torneos", torneo.Id, AuditAction.Delete, valoresAnteriores: torneo, cancellationToken: cancellationToken);
        return NoContent();
    }
}
