using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LigaFutbol.Infrastructure.Persistence;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/public")]
[AllowAnonymous]
public sealed class PublicController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;

    public PublicController(LigaFutbolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("onboarding")]
    public IActionResult Onboarding()
    {
        return Ok(new
        {
            app = "LigaFutbol",
            descripcion = "Sistema integral para administrar torneos, equipos, partidos, estadisticas y resultados.",
            funcionalidades = new[] { "Torneos", "Equipos", "Partidos", "Estadisticas", "Resultados" }
        });
    }

    [HttpGet("torneos")]
    public async Task<IActionResult> TorneosPublicos(CancellationToken cancellationToken)
    {
        var torneos = await _dbContext.Torneos
            .Where(x => x.Activo && !x.IsDeleted)
            .OrderBy(x => x.Nombre)
            .Select(x => new { x.Id, x.Nombre, x.Descripcion, x.FechaInicio, x.FechaFin })
            .ToListAsync(cancellationToken);

        return Ok(torneos);
    }
}
