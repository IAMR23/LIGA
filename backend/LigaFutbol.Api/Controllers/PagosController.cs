using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

public sealed record PagoRequest(Guid? PartidoId, Guid? EquipoId, string Concepto, decimal Valor, string Estado = "PENDIENTE");

[ApiController]
[Route("api/pagos")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,VOCAL")]
public sealed class PagosController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public PagosController(LigaFutbolDbContext dbContext, IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Pagos.Include(x => x.Equipo).Include(x => x.Partido).Where(x => !x.IsDeleted).ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Create(PagoRequest request, CancellationToken cancellationToken)
    {
        var pago = new Pago { PartidoId = request.PartidoId, EquipoId = request.EquipoId, Concepto = request.Concepto, Valor = request.Valor, Estado = request.Estado };
        _dbContext.Pagos.Add(pago);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _auditService.RegisterAsync("pagos", pago.Id, AuditAction.Create, valoresNuevos: pago, cancellationToken: cancellationToken);
        return Ok(pago);
    }
}

