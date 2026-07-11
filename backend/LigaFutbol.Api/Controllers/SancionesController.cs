using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record SancionRequest(Guid? JugadorId, Guid? EquipoId, Guid? PartidoId, string Tipo, string Motivo, int FechasSuspension, bool Activa = true);

[ApiController]
[Route("api/sanciones")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,DELEGADO,JUGADOR")]
public sealed class SancionesController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public SancionesController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Sanciones.Include(x => x.Jugador).Include(x => x.Equipo).Where(x => !x.IsDeleted).ToListAsync(cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Create(SancionRequest request, CancellationToken cancellationToken)
    {
        var sancion = new Sancion
        {
            JugadorId = request.JugadorId,
            EquipoId = request.EquipoId,
            PartidoId = request.PartidoId,
            Tipo = request.Tipo,
            Motivo = request.Motivo,
            FechasSuspension = request.FechasSuspension,
            Activa = request.Activa
        };
        _dbContext.Sanciones.Add(sancion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _auditService.RegisterAsync("sanciones", sancion.Id, AuditAction.Create, valoresNuevos: sancion, cancellationToken: cancellationToken);
        return Ok(sancion);
    }
}

