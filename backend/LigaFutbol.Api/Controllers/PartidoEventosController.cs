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
public sealed record CorregirEventoRequest(Guid? EquipoId, Guid? JugadorId, string Tipo, int Minuto, string? Descripcion, string Motivo);

[ApiController]
[Route("api/partido-eventos")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,ARBITRO")]
public sealed class PartidoEventosController : ControllerBase
{
    private static readonly HashSet<string> TiposPermitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "GOL",
        "TARJETA_AMARILLA",
        "TARJETA_ROJA",
        "SUSTITUCION",
        "OBSERVACION"
    };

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
    public async Task<IActionResult> Get([FromQuery] Guid? partidoId, CancellationToken cancellationToken)
    {
        var query = _dbContext.PartidoEventos
            .AsNoTracking()
            .Include(x => x.Partido).ThenInclude(x => x.EquipoLocal)
            .Include(x => x.Partido).ThenInclude(x => x.EquipoVisitante)
            .Include(x => x.Equipo)
            .Include(x => x.Jugador)
            .Where(x => !x.IsDeleted);

        if (partidoId.HasValue)
        {
            query = query.Where(x => x.PartidoId == partidoId.Value);
        }

        return Ok(await query
            .OrderByDescending(x => x.Partido.FechaProgramada)
            .ThenBy(x => x.Minuto)
            .ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Create(PartidoEventoRequest request, CancellationToken cancellationToken)
    {
        var partido = await _dbContext.Partidos.FirstOrDefaultAsync(x => x.Id == request.PartidoId && !x.IsDeleted, cancellationToken);
        if (partido is null) return NotFound("Partido no encontrado");
        if (partido.Estado == EstadoPartido.Cerrado) throw new AppException("Un partido cerrado no puede recibir eventos directamente");

        var datos = await ValidateEventAsync(partido, request.EquipoId, request.JugadorId, request.Tipo, request.Minuto, cancellationToken);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var evento = new PartidoEvento
            {
                PartidoId = request.PartidoId,
                EquipoId = datos.EquipoId,
                JugadorId = datos.JugadorId,
                Tipo = datos.Tipo,
                Minuto = request.Minuto,
                Descripcion = NormalizeOptional(request.Descripcion)
            };
            _dbContext.PartidoEventos.Add(evento);
            ApplyGoalDelta(partido, evento.Tipo, evento.EquipoId, 1);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync(
                "partido_eventos",
                evento.Id,
                AuditAction.Create,
                valoresNuevos: EventSnapshot(evento),
                cancellationToken: cancellationToken);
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
        if (string.IsNullOrWhiteSpace(request.Motivo))
        {
            throw new AppException("El motivo de la correccion es obligatorio");
        }

        var evento = await _dbContext.PartidoEventos
            .Include(x => x.Partido)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (evento is null) return NotFound();

        var datos = await ValidateEventAsync(evento.Partido, request.EquipoId, request.JugadorId, request.Tipo, request.Minuto, cancellationToken);
        var before = EventSnapshot(evento);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            ApplyGoalDelta(evento.Partido, evento.Tipo, evento.EquipoId, -1);
            evento.EquipoId = datos.EquipoId;
            evento.JugadorId = datos.JugadorId;
            evento.Tipo = datos.Tipo;
            evento.Minuto = request.Minuto;
            evento.Descripcion = NormalizeOptional(request.Descripcion);
            ApplyGoalDelta(evento.Partido, evento.Tipo, evento.EquipoId, 1);

            var after = EventSnapshot(evento);
            _dbContext.PartidoEventoCorrecciones.Add(new PartidoEventoCorreccion
            {
                PartidoEventoId = evento.Id,
                CorregidoPor = _currentUserService.UserId ?? throw new AppException("No se pudo identificar al usuario"),
                ValoresAnteriores = LigaFutbolDbContext.ToJson(before),
                ValoresNuevos = LigaFutbolDbContext.ToJson(after),
                Motivo = request.Motivo.Trim()
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("partido_eventos", evento.Id, AuditAction.CorreccionEvento, before, after, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(evento);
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
        var evento = await _dbContext.PartidoEventos
            .Include(x => x.Partido)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (evento is null) return NotFound();
        if (evento.Partido.Estado == EstadoPartido.Cerrado && !User.IsInRole("SUPER_USUARIO"))
        {
            throw new AppException("Solo el SUPER_USUARIO puede eliminar eventos de un partido cerrado");
        }

        var before = EventSnapshot(evento);
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            ApplyGoalDelta(evento.Partido, evento.Tipo, evento.EquipoId, -1);
            evento.IsDeleted = true;
            evento.DeletedAt = DateTime.UtcNow;
            evento.DeletedBy = _currentUserService.UserId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("partido_eventos", evento.Id, AuditAction.Delete, valoresAnteriores: before, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return NoContent();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<(string Tipo, Guid? EquipoId, Guid? JugadorId)> ValidateEventAsync(
        Partido partido,
        Guid? equipoId,
        Guid? jugadorId,
        string tipo,
        int minuto,
        CancellationToken cancellationToken)
    {
        var normalizedType = tipo?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!TiposPermitidos.Contains(normalizedType))
        {
            throw new AppException("El tipo de evento no es valido");
        }

        if (minuto is < 0 or > 150)
        {
            throw new AppException("El minuto debe estar entre 0 y 150");
        }

        if (jugadorId.HasValue)
        {
            var jugador = await _dbContext.Jugadores
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == jugadorId.Value && x.Activo && !x.IsDeleted, cancellationToken);
            if (jugador is null) throw new AppException("El jugador seleccionado no existe o esta inactivo");
            if (equipoId.HasValue && equipoId.Value != jugador.EquipoId)
            {
                throw new AppException("El jugador no pertenece al equipo seleccionado");
            }
            equipoId ??= jugador.EquipoId;
        }

        if (equipoId.HasValue && equipoId.Value != partido.EquipoLocalId && equipoId.Value != partido.EquipoVisitanteId)
        {
            throw new AppException("El equipo seleccionado no participa en el partido");
        }

        if (normalizedType == "GOL" && !equipoId.HasValue)
        {
            throw new AppException("Un gol debe estar asociado a uno de los equipos del partido");
        }

        return (normalizedType, equipoId, jugadorId);
    }

    private static void ApplyGoalDelta(Partido partido, string tipo, Guid? equipoId, int delta)
    {
        if (!tipo.Equals("GOL", StringComparison.OrdinalIgnoreCase)) return;

        if (equipoId == partido.EquipoLocalId)
        {
            partido.GolesLocal = Math.Max(0, partido.GolesLocal + delta);
        }
        else if (equipoId == partido.EquipoVisitanteId)
        {
            partido.GolesVisitante = Math.Max(0, partido.GolesVisitante + delta);
        }
    }

    private static object EventSnapshot(PartidoEvento evento) => new
    {
        evento.PartidoId,
        evento.EquipoId,
        evento.JugadorId,
        evento.Tipo,
        evento.Minuto,
        evento.Descripcion
    };

    private static string? NormalizeOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
