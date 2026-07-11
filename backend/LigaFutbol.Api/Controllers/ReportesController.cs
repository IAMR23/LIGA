using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Application.Reportes;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/reportes")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN")]
public sealed class ReportesController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;
    private readonly IReportService _reportService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public ReportesController(
        LigaFutbolDbContext dbContext,
        IReportService reportService,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _dbContext = dbContext;
        _reportService = reportService;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Reportes.Where(x => x.Activo && !x.IsDeleted).OrderBy(x => x.Nombre).ToListAsync(cancellationToken));
    }

    [HttpGet("{codigo}")]
    public async Task<IActionResult> GetByCodigo(string codigo, CancellationToken cancellationToken)
    {
        var reporte = await _dbContext.Reportes.FirstOrDefaultAsync(x => x.Codigo == codigo && x.Activo && !x.IsDeleted, cancellationToken);
        return reporte is null ? NotFound() : Ok(reporte);
    }

    [HttpPost("{codigo}/export")]
    public async Task<IActionResult> Export(string codigo, ReportExportRequest request, CancellationToken cancellationToken)
    {
        var reporte = await _dbContext.Reportes.FirstOrDefaultAsync(x => x.Codigo == codigo && x.Activo && !x.IsDeleted, cancellationToken);
        if (reporte is null) return NotFound();

        var formato = request.Formato.ToUpperInvariant();
        var file = formato == "PDF"
            ? await _reportService.GeneratePdfAsync(codigo, request.Filtros, cancellationToken)
            : await _reportService.GenerateExcelAsync(codigo, request.Filtros, cancellationToken);

        var ejecucion = new ReporteEjecucion
        {
            ReporteId = reporte.Id,
            UsuarioId = _currentUserService.UserId ?? Guid.Empty,
            Formato = formato,
            Filtros = LigaFutbolDbContext.ToJson(request.Filtros ?? new ReportFilterRequest(null, null, null, null, null, null, null, null, null, null, null)),
            Estado = "EXITOSA",
            IpAddress = _currentUserService.IpAddress,
            UserAgent = _currentUserService.UserAgent
        };
        _dbContext.ReporteEjecuciones.Add(ejecucion);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _auditService.RegisterAsync("reportes", reporte.Id, formato == "PDF" ? AuditAction.ExportPdf : AuditAction.ExportExcel, valoresNuevos: ejecucion, cancellationToken: cancellationToken);

        return File(file.Content, file.ContentType, file.FileName);
    }
}

