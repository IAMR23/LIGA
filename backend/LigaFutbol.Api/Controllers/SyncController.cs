using Microsoft.AspNetCore.Mvc;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/sync")]
public sealed class SyncController : ControllerBase
{
    [HttpGet("conflictos")]
    public IActionResult Conflictos() => Ok(Array.Empty<object>());
}

