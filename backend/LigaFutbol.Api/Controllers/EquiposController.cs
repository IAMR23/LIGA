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
[Authorize(Roles = "SUPER_USUARIO,ADMIN,DELEGADO")]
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
        var equipos = await _dbContext.Equipos.Include(x => x.Torneo).Where(x => !x.IsDeleted).OrderBy(x => x.Nombre).ToListAsync(cancellationToken);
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
}

