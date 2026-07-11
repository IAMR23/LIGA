using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record JugadorRequest(Guid EquipoId, Guid? UsuarioId, string NombreCompleto, string? Documento, int? NumeroCamiseta, string? Posicion, bool Activo = true);

[ApiController]
[Route("api/jugadores")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,DELEGADO,JUGADOR")]
public sealed class JugadoresController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public JugadoresController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Jugadores.Include(x => x.Equipo).Where(x => !x.IsDeleted).OrderBy(x => x.NombreCompleto).ToListAsync(cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Create(JugadorRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var jugador = new Jugador
            {
                EquipoId = request.EquipoId,
                UsuarioId = request.UsuarioId,
                NombreCompleto = request.NombreCompleto,
                Documento = request.Documento,
                NumeroCamiseta = request.NumeroCamiseta,
                Posicion = request.Posicion,
                Activo = request.Activo
            };
            _dbContext.Jugadores.Add(jugador);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("jugadores", jugador.Id, AuditAction.Create, valoresNuevos: jugador, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(jugador);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}

