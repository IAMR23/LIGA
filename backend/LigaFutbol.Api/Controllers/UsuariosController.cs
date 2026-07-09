using LigaFutbol.Domain.Enums;
using LigaFutbol.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "SUPER_USUARIO,ADMIN")]
public sealed class UsuariosController : ControllerBase
{
    private readonly LigaFutbolDbContext _dbContext;

    public UsuariosController(LigaFutbolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var usuarios = await _dbContext.Usuarios
            .Include(x => x.UsuarioRoles).ThenInclude(x => x.Rol)
            .Where(x => !x.IsDeleted)
            .Select(x => new
            {
                x.Id,
                x.NombreCompleto,
                x.Email,
                x.Username,
                x.Activo,
                Roles = x.UsuarioRoles.Select(ur => ur.Rol.Nombre)
            })
            .ToListAsync(cancellationToken);

        return Ok(usuarios);
    }
}
