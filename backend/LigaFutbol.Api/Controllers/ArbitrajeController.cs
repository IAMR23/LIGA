using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/arbitraje")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN,ARBITRO")]
public sealed class ArbitrajeController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;

    public ArbitrajeController(LigaFutbolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("partidos")]
    public async Task<IActionResult> PartidosAsignados(CancellationToken cancellationToken)
    {
        var partidos = await _dbContext.Partidos
            .Include(x => x.EquipoLocal)
            .Include(x => x.EquipoVisitante)
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.FechaProgramada)
            .ToListAsync(cancellationToken);

        return Ok(partidos);
    }
}

