using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/public")]
[AllowAnonymous]
public sealed class PublicController : ControllerBase
{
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
    public IActionResult TorneosPublicos()
    {
        return Ok(Array.Empty<object>());
    }
}

