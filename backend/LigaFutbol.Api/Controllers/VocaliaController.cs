using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record VocaliaRequest(Guid PartidoId, Guid? VocalUsuarioId, string? Observaciones);

[ApiController]
[Route("api/vocalia")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,VOCAL")]
public sealed class VocaliaController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public VocaliaController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Vocalias.Include(x => x.Partido).Where(x => !x.IsDeleted).ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Create(VocaliaRequest request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var vocalia = new Vocalia { PartidoId = request.PartidoId, VocalUsuarioId = request.VocalUsuarioId, Observaciones = request.Observaciones };
            _dbContext.Vocalias.Add(vocalia);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _auditService.RegisterAsync("vocalias", vocalia.Id, AuditAction.Create, valoresNuevos: vocalia, cancellationToken: cancellationToken);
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
        vocalia.Firmada = true;
        vocalia.FirmadaAt = DateTime.UtcNow;
        vocalia.Cerrada = true;
        vocalia.CerradaAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _auditService.RegisterAsync("vocalias", vocalia.Id, AuditAction.Update, valoresNuevos: vocalia, cancellationToken: cancellationToken);
        return Ok(vocalia);
    }
}

