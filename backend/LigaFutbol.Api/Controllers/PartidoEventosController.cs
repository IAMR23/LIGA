using LigaFutbol.Application.Common.Exceptions;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record PartidoEventoRequest(Guid PartidoId, Guid? EquipoId, Guid? JugadorId, string Tipo, int Minuto, string? Descripcion);
public sealed record CorregirEventoRequest(string Tipo, int Minuto, string? Descripcion, string Motivo);

[ApiController]
[Route("api/partido-eventos")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,ARBITRO")]
public sealed class PartidoEventosController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUserService;

    public PartidoEventosController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.PartidoEventos.Include(x => x.Partido).Where(x => !x.IsDeleted).OrderBy(x => x.Minuto).ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Create(PartidoEventoRequest request, CancellationToken cancellationToken)
    {
        var partido = await _dbContext.Partidos.FirstOrDefaultAsync(x => x.Id == request.PartidoId && !x.IsDeleted, cancellationToken);
        if (partido is null) return NotFound("Partido no encontrado");
        if (partido.Estado == EstadoPartido.Cerrado) throw new AppException("Un partido cerrado no puede recibir eventos directamente");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var evento = new PartidoEvento
            {
                PartidoId = request.PartidoId,
                EquipoId = request.EquipoId,
                JugadorId = request.JugadorId,
                Tipo = request.Tipo,
                Minuto = request.Minuto,
                Descripcion = request.Descripcion
            };
            _dbContext.PartidoEventos.Add(evento);
            if (request.Tipo.Equals("GOL", StringComparison.OrdinalIgnoreCase))
            {
                if (request.EquipoId == partido.EquipoLocalId) partido.GolesLocal++;
                if (request.EquipoId == partido.EquipoVisitanteId) partido.GolesVisitante++;
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("partido_eventos", evento.Id, AuditAction.Create, valoresNuevos: evento, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(evento);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPost("{id:guid}/corregir")]
    [Authorize(Roles = "SUPER_USUARIO")]
    public async Task<IActionResult> Corregir(Guid id, CorregirEventoRequest request, CancellationToken cancellationToken)
    {
        var evento = await _dbContext.PartidoEventos.Include(x => x.Partido).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (evento is null) return NotFound();

        var before = new { evento.Tipo, evento.Minuto, evento.Descripcion };
        evento.Tipo = request.Tipo;
        evento.Minuto = request.Minuto;
        evento.Descripcion = request.Descripcion;
        _dbContext.PartidoEventoCorrecciones.Add(new PartidoEventoCorreccion
        {
            PartidoEventoId = evento.Id,
            CorregidoPor = _currentUserService.UserId ?? Guid.Empty,
            ValoresAnteriores = LigaFutbolDbContext.ToJson(before),
            ValoresNuevos = LigaFutbolDbContext.ToJson(new { evento.Tipo, evento.Minuto, evento.Descripcion }),
            Motivo = request.Motivo
        });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _auditService.RegisterAsync("partido_eventos", evento.Id, AuditAction.CorreccionEvento, before, evento, cancellationToken);
        return Ok(evento);
    }
}

