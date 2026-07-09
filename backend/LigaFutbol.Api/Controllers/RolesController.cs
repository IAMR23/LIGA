using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize(Roles = RolSistema.SuperUsuario)]
public sealed class RolesController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;

    public RolesController(LigaFutbolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        return Ok(await _dbContext.Roles.OrderBy(x => x.Nombre).ToListAsync(cancellationToken));
    }
}

