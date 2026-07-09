using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/logs")]
[Authorize(Roles = RolSistema.SuperUsuario)]
public sealed class LogsController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;

    public LogsController(LigaFutbolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("auditoria")]
    public async Task<IActionResult> Auditoria(CancellationToken cancellationToken)
    {
        var logs = await _dbContext.AuditLogs
            .OrderByDescending(x => x.CreatedAt)
            .Take(200)
            .ToListAsync(cancellationToken);

        return Ok(logs);
    }

    [HttpGet("ingresos")]
    public async Task<IActionResult> Ingresos(CancellationToken cancellationToken)
    {
        var logs = await _dbContext.UserLoginLogs
            .OrderByDescending(x => x.FechaIngreso)
            .Take(200)
            .ToListAsync(cancellationToken);

        return Ok(logs);
    }

    [HttpGet("errores")]
    public async Task<IActionResult> Errores(CancellationToken cancellationToken)
    {
        var logs = await _dbContext.ErrorLogs
            .OrderByDescending(x => x.CreatedAt)
            .Take(200)
            .ToListAsync(cancellationToken);

        return Ok(logs);
    }

    [HttpGet("sync")]
    public IActionResult Sync()
    {
        return Ok(Array.Empty<object>());
    }
}

