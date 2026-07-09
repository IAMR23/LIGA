using Microsoft.AspNetCore.Mvc;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/estadisticas")]
public sealed class EstadisticasController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { });
}

