using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Entities;
using LigaFutbol.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LigaFutbol.Infrastructure.Persistence;

public sealed class DatabaseSeeder : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(IServiceProvider serviceProvider, ILogger<DatabaseSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LigaFutbolDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.EnsureCreatedAsync(cancellationToken);
        await SeedRolesAsync(db, cancellationToken);
        await SeedPermissionsAsync(db, cancellationToken);
        await SeedSuperUserAsync(db, configuration, passwordHasher, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static async Task SeedRolesAsync(LigaFutbolDbContext db, CancellationToken cancellationToken)
    {
        foreach (var rolNombre in RolSistema.Todos)
        {
            if (!await db.Roles.AnyAsync(x => x.Nombre == rolNombre, cancellationToken))
            {
                db.Roles.Add(new Rol
                {
                    Nombre = rolNombre,
                    Descripcion = $"Rol {rolNombre}",
                    Activo = true
                });
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedPermissionsAsync(LigaFutbolDbContext db, CancellationToken cancellationToken)
    {
        var modules = new[]
        {
            "torneos", "equipos", "jugadores", "partidos", "arbitraje", "vocalia",
            "sanciones", "pagos", "estadisticas", "reportes", "logs", "usuarios",
            "roles", "permisos", "sync_conflictos"
        };
        var actions = new[] { "ver", "crear", "editar", "eliminar", "exportar", "aprobar", "corregir", "cerrar", "firmar" };

        foreach (var module in modules)
        {
            foreach (var action in actions)
            {
                var code = $"{module}.{action}";
                if (!await db.Permisos.AnyAsync(x => x.Codigo == code, cancellationToken))
                {
                    db.Permisos.Add(new Permiso
                    {
                        Modulo = module,
                        Accion = action,
                        Codigo = code,
                        Descripcion = $"{action} {module}",
                        Activo = true
                    });
                }
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        var superUsuario = await db.Roles.SingleAsync(x => x.Nombre == RolSistema.SuperUsuario, cancellationToken);
        var allPermisos = await db.Permisos.ToListAsync(cancellationToken);

        foreach (var permiso in allPermisos)
        {
            if (!await db.RolPermisos.AnyAsync(x => x.RolId == superUsuario.Id && x.PermisoId == permiso.Id, cancellationToken))
            {
                db.RolPermisos.Add(new RolPermiso { RolId = superUsuario.Id, PermisoId = permiso.Id });
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedSuperUserAsync(
        LigaFutbolDbContext db,
        IConfiguration configuration,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken)
    {
        var email = configuration["SUPER_USER_EMAIL"] ?? "superadmin@ligafutbol.com";
        var username = configuration["SUPER_USER_USERNAME"] ?? "superadmin";
        var password = configuration["SUPER_USER_PASSWORD"] ?? "ChangeMe123";

        var superRole = await db.Roles.SingleAsync(x => x.Nombre == RolSistema.SuperUsuario, cancellationToken);
        var user = await db.Usuarios
            .Include(x => x.UsuarioRoles)
            .FirstOrDefaultAsync(x => x.Email == email || x.Username == username, cancellationToken);

        if (user is null)
        {
            user = new Usuario
            {
                NombreCompleto = "Super Administrador",
                Email = email,
                Username = username,
                PasswordHash = passwordHasher.Hash(password),
                Activo = true
            };
            user.UsuarioRoles.Add(new UsuarioRol { Usuario = user, RolId = superRole.Id });
            db.Usuarios.Add(user);
            await db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Usuario SUPER_USUARIO inicial creado: {Username}", username);
            return;
        }

        if (user.UsuarioRoles.All(x => x.RolId != superRole.Id))
        {
            user.UsuarioRoles.Add(new UsuarioRol { UsuarioId = user.Id, RolId = superRole.Id });
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
