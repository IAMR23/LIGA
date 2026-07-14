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
[Authorize(Roles = "SUPER_USUARIO,ADMIN,DELEGADO,JUGADOR,ARBITRO")]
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
        return Ok(await _dbContext.Jugadores.AsNoTracking().Include(x => x.Equipo).Where(x => !x.IsDeleted).OrderBy(x => x.NombreCompleto).ToListAsync(cancellationToken));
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

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SUPER_USUARIO,ADMIN")]
    public async Task<IActionResult> Update(Guid id, JugadorRequest request, CancellationToken cancellationToken)
    {
        var jugador = await _dbContext.Jugadores.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (jugador is null) return NotFound();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var before = new { jugador.EquipoId, jugador.UsuarioId, jugador.NombreCompleto, jugador.Documento, jugador.NumeroCamiseta, jugador.Posicion, jugador.Activo };
            jugador.EquipoId = request.EquipoId;
            jugador.UsuarioId = request.UsuarioId;
            jugador.NombreCompleto = request.NombreCompleto.Trim();
            jugador.Documento = request.Documento?.Trim();
            jugador.NumeroCamiseta = request.NumeroCamiseta;
            jugador.Posicion = request.Posicion?.Trim();
            jugador.Activo = request.Activo;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("jugadores", jugador.Id, AuditAction.Update, before, jugador, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(jugador);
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
        var jugador = await _dbContext.Jugadores.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (jugador is null) return NotFound();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            jugador.IsDeleted = true;
            jugador.DeletedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("jugadores", jugador.Id, AuditAction.Delete, valoresAnteriores: jugador, cancellationToken: cancellationToken);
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
