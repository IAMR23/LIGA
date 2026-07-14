using LigaFutbol.Application.Common.Exceptions;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record VocaliaRequest(Guid PartidoId, Guid? VocalUsuarioId, string? Observaciones);
public sealed record ActualizarVocaliaRequest(Guid? VocalUsuarioId, string? Observaciones);

[ApiController]
[Route("api/vocalia")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,VOCAL")]
public sealed class VocaliaController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUserService;

    public VocaliaController(
        LigaFutbolDbContext dbContext,
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid? partidoId, CancellationToken cancellationToken)
    {
        var query = _dbContext.Vocalias.AsNoTracking().Where(x => !x.IsDeleted);
        if (partidoId.HasValue)
        {
            query = query.Where(x => x.PartidoId == partidoId.Value);
        }

        var vocalias = await query
            .OrderByDescending(x => x.Partido.FechaProgramada)
            .Select(x => new
            {
                x.Id,
                x.PartidoId,
                x.VocalUsuarioId,
                x.Observaciones,
                x.Firmada,
                x.FirmadaAt,
                x.Cerrada,
                x.CerradaAt,
                Partido = new
                {
                    x.Partido.Id,
                    x.Partido.FechaProgramada,
                    x.Partido.Estado,
                    x.Partido.GolesLocal,
                    x.Partido.GolesVisitante,
                    EquipoLocal = new { x.Partido.EquipoLocal.Id, x.Partido.EquipoLocal.Nombre },
                    EquipoVisitante = new { x.Partido.EquipoVisitante.Id, x.Partido.EquipoVisitante.Nombre }
                },
                VocalUsuario = x.VocalUsuario == null ? null : new
                {
                    x.VocalUsuario.Id,
                    x.VocalUsuario.NombreCompleto,
                    x.VocalUsuario.Username
                }
            })
            .ToListAsync(cancellationToken);

        return Ok(vocalias);
    }

    [HttpGet("vocales")]
    public async Task<IActionResult> GetVocales(CancellationToken cancellationToken)
    {
        var vocales = await _dbContext.Usuarios
            .AsNoTracking()
            .Where(x => x.Activo && !x.IsDeleted && x.UsuarioRoles.Any(ur => ur.Rol.Nombre == "VOCAL"))
            .OrderBy(x => x.NombreCompleto)
            .Select(x => new { x.Id, x.NombreCompleto, x.Username })
            .ToListAsync(cancellationToken);
        return Ok(vocales);
    }

    [HttpPost]
    public async Task<IActionResult> Create(VocaliaRequest request, CancellationToken cancellationToken)
    {
        var partido = await _dbContext.Partidos
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PartidoId && !x.IsDeleted, cancellationToken);
        if (partido is null) return NotFound("Partido no encontrado");
        if (partido.Estado == EstadoPartido.Cerrado) throw new AppException("No se puede crear la vocalia de un partido cerrado");
        var existing = await _dbContext.Vocalias.FirstOrDefaultAsync(x => x.PartidoId == request.PartidoId, cancellationToken);
        if (existing is { IsDeleted: false })
        {
            throw new AppException("El partido ya tiene una vocalia registrada");
        }

        var vocalUsuarioId = await ResolveVocalAsync(request.VocalUsuarioId, cancellationToken);
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var vocalia = existing ?? new Vocalia { PartidoId = request.PartidoId };
            vocalia.VocalUsuarioId = vocalUsuarioId;
            vocalia.Observaciones = NormalizeOptional(request.Observaciones);
            vocalia.Firmada = false;
            vocalia.FirmadaAt = null;
            vocalia.Cerrada = false;
            vocalia.CerradaAt = null;
            vocalia.IsDeleted = false;
            vocalia.DeletedAt = null;
            vocalia.DeletedBy = null;

            if (existing is null)
            {
                _dbContext.Vocalias.Add(vocalia);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("vocalias", vocalia.Id, AuditAction.Create, valoresNuevos: VocaliaSnapshot(vocalia), cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(vocalia);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ActualizarVocaliaRequest request, CancellationToken cancellationToken)
    {
        var vocalia = await _dbContext.Vocalias.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (vocalia is null) return NotFound();
        if (vocalia.Cerrada) throw new AppException("Una vocalia cerrada no puede editarse");
        if (!CanOperate(vocalia)) return Forbid();

        var vocalUsuarioId = IsManager()
            ? await ResolveVocalAsync(request.VocalUsuarioId, cancellationToken)
            : _currentUserService.UserId;
        var before = VocaliaSnapshot(vocalia);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            vocalia.VocalUsuarioId = vocalUsuarioId;
            vocalia.Observaciones = NormalizeOptional(request.Observaciones);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("vocalias", vocalia.Id, AuditAction.Update, before, VocaliaSnapshot(vocalia), cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(vocalia);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPost("{id:guid}/firmar")]
    public async Task<IActionResult> Firmar(Guid id, CancellationToken cancellationToken)
    {
        var vocalia = await _dbContext.Vocalias.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (vocalia is null) return NotFound();
        if (vocalia.Cerrada) throw new AppException("La vocalia ya esta cerrada");
        if (!CanOperate(vocalia)) return Forbid();
        if (vocalia.Firmada) return Ok(vocalia);

        var before = VocaliaSnapshot(vocalia);
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            if (!vocalia.VocalUsuarioId.HasValue && User.IsInRole("VOCAL"))
            {
                vocalia.VocalUsuarioId = _currentUserService.UserId;
            }
            vocalia.Firmada = true;
            vocalia.FirmadaAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("vocalias", vocalia.Id, AuditAction.Update, before, VocaliaSnapshot(vocalia), cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(vocalia);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    [HttpPost("{id:guid}/cerrar")]
    public async Task<IActionResult> Cerrar(Guid id, CancellationToken cancellationToken)
    {
        var vocalia = await _dbContext.Vocalias.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (vocalia is null) return NotFound();
        if (!CanOperate(vocalia)) return Forbid();
        if (!vocalia.Firmada) throw new AppException("La vocalia debe firmarse antes de cerrarse");
        if (vocalia.Cerrada) return Ok(vocalia);

        var before = VocaliaSnapshot(vocalia);
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            vocalia.Cerrada = true;
            vocalia.CerradaAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("vocalias", vocalia.Id, AuditAction.Update, before, VocaliaSnapshot(vocalia), cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Ok(vocalia);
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
        var vocalia = await _dbContext.Vocalias.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (vocalia is null) return NotFound();
        if (vocalia.Cerrada && !User.IsInRole("SUPER_USUARIO"))
        {
            throw new AppException("Solo el SUPER_USUARIO puede eliminar una vocalia cerrada");
        }

        var before = VocaliaSnapshot(vocalia);
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            vocalia.IsDeleted = true;
            vocalia.DeletedAt = DateTime.UtcNow;
            vocalia.DeletedBy = _currentUserService.UserId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("vocalias", vocalia.Id, AuditAction.Delete, valoresAnteriores: before, cancellationToken: cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return NoContent();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private bool IsManager() => User.IsInRole("SUPER_USUARIO") || User.IsInRole("ADMIN");

    private bool CanOperate(Vocalia vocalia) =>
        IsManager() || !vocalia.VocalUsuarioId.HasValue || vocalia.VocalUsuarioId == _currentUserService.UserId;

    private async Task<Guid?> ResolveVocalAsync(Guid? vocalUsuarioId, CancellationToken cancellationToken)
    {
        if (!vocalUsuarioId.HasValue && User.IsInRole("VOCAL"))
        {
            vocalUsuarioId = _currentUserService.UserId;
        }

        if (!vocalUsuarioId.HasValue) return null;

        var isVocal = await _dbContext.Usuarios.AsNoTracking().AnyAsync(
            x => x.Id == vocalUsuarioId.Value && x.Activo && !x.IsDeleted && x.UsuarioRoles.Any(ur => ur.Rol.Nombre == "VOCAL"),
            cancellationToken);
        if (!isVocal) throw new AppException("El usuario seleccionado no tiene el rol VOCAL");
        return vocalUsuarioId;
    }

    private static object VocaliaSnapshot(Vocalia vocalia) => new
    {
        vocalia.PartidoId,
        vocalia.VocalUsuarioId,
        vocalia.Observaciones,
        vocalia.Firmada,
        vocalia.FirmadaAt,
        vocalia.Cerrada,
        vocalia.CerradaAt
    };

    private static string? NormalizeOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
