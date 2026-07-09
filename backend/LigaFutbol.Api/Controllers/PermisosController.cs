using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/permisos")]
[Authorize(Roles = RolSistema.SuperUsuario)]
public sealed class PermisosController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;

    public PermisosController(LigaFutbolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Permisos.OrderBy(x => x.Modulo).ThenBy(x => x.Accion).ToListAsync(cancellationToken));
    }
}

