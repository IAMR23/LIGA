using System.Diagnostics;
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
        var stopwatch = Stopwatch.StartNew();
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LigaFutbolDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        var step = Stopwatch.StartNew();
        await EnsureDatabaseCreatedAsync(db, cancellationToken);
        LogStep("esquema", step);

        if (await IsSeedCurrentAsync(db, configuration, cancellationToken))
        {
            LogStep("verificacion de datos base", step);
            await WarmupPersistenceAsync(db, configuration, cancellationToken);
            LogStep("calentamiento EF", step);
            stopwatch.Stop();
            _logger.LogInformation("Inicializacion de base completada en {ElapsedMs} ms", stopwatch.Elapsed.TotalMilliseconds);
            return;
        }

        await SeedRolesAsync(db, cancellationToken);
        LogStep("roles", step);
        await SeedPermissionsAsync(db, cancellationToken);
        LogStep("permisos", step);
        var superUser = await SeedSuperUserAsync(db, configuration, passwordHasher, cancellationToken);
        LogStep("super usuario", step);
        await SeedReportsAsync(db, cancellationToken);
        LogStep("reportes", step);
        await SeedDemoLeagueAsync(db, superUser.Id, cancellationToken);
        LogStep("liga demo", step);
        await WarmupPersistenceAsync(db, configuration, cancellationToken);
        LogStep("calentamiento EF", step);
        stopwatch.Stop();
        _logger.LogInformation("Inicializacion de base completada en {ElapsedMs} ms", stopwatch.Elapsed.TotalMilliseconds);

        void LogStep(string name, Stopwatch timer)
        {
            _logger.LogInformation("Inicializacion: {Step} en {ElapsedMs} ms", name, timer.Elapsed.TotalMilliseconds);
            timer.Restart();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static async Task EnsureDatabaseCreatedAsync(LigaFutbolDbContext db, CancellationToken cancellationToken)
    {
        var connection = db.Database.GetDbConnection();
        var closeConnection = connection.State != System.Data.ConnectionState.Open;

        try
        {
            if (closeConnection)
            {
                await connection.OpenAsync(cancellationToken);
            }

            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT to_regclass('public.usuarios') IS NOT NULL
                   AND to_regclass('public.roles') IS NOT NULL
                   AND to_regclass('public.permisos') IS NOT NULL
                   AND to_regclass('public.rol_permisos') IS NOT NULL
                   AND to_regclass('public.reportes') IS NOT NULL
                   AND to_regclass('public.torneos') IS NOT NULL;
                """;

            if (await command.ExecuteScalarAsync(cancellationToken) is true)
            {
                return;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            // EnsureCreated provides the useful provider error when the database is unavailable.
        }
        finally
        {
            if (closeConnection && connection.State != System.Data.ConnectionState.Closed)
            {
                await connection.CloseAsync();
            }
        }

        await db.Database.EnsureCreatedAsync(cancellationToken);
    }

    private static async Task<bool> IsSeedCurrentAsync(
        LigaFutbolDbContext db,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var connection = db.Database.GetDbConnection();
        var closeConnection = connection.State != System.Data.ConnectionState.Open;

        try
        {
            if (closeConnection)
            {
                await connection.OpenAsync(cancellationToken);
            }

            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT
                    (SELECT COUNT(DISTINCT nombre) FROM roles
                     WHERE nombre IN ('SUPER_USUARIO', 'ADMIN', 'ARBITRO', 'VOCAL', 'DELEGADO', 'JUGADOR', 'PUBLICO')) = 7
                AND (SELECT COUNT(*) FROM permisos
                     WHERE modulo IN ('torneos', 'equipos', 'jugadores', 'partidos', 'arbitraje', 'vocalia',
                                      'sanciones', 'pagos', 'estadisticas', 'reportes', 'logs', 'usuarios',
                                      'roles', 'permisos', 'sync_conflictos')
                       AND accion IN ('ver', 'crear', 'editar', 'eliminar', 'exportar', 'aprobar', 'corregir', 'cerrar', 'firmar')) >= 135
                AND (SELECT COUNT(DISTINCT codigo) FROM reportes
                     WHERE codigo IN ('PARTIDOS_TORNEO', 'GOLES_JUGADOR', 'GOLES_EQUIPO', 'TARJETAS', 'SANCIONES',
                                      'TABLA_POSICIONES', 'VOCALIAS', 'ARBITRAJE', 'LOGS_INGRESO', 'AUDITORIA')) = 10
                AND EXISTS (
                    SELECT 1
                    FROM usuarios u
                    JOIN usuario_roles ur ON ur.usuario_id = u.id
                    JOIN roles r ON r.id = ur.rol_id
                    WHERE (u.email = @email OR u.username = @username)
                      AND r.nombre = 'SUPER_USUARIO'
                      AND u.activo = TRUE
                      AND u.is_deleted = FALSE)
                AND NOT EXISTS (
                    SELECT 1
                    FROM permisos p
                    WHERE NOT EXISTS (
                        SELECT 1
                        FROM rol_permisos rp
                        JOIN roles r ON r.id = rp.rol_id
                        WHERE rp.permiso_id = p.id AND r.nombre = 'SUPER_USUARIO'))
                AND EXISTS (SELECT 1 FROM torneos);
                """;

            AddParameter(command, "email", configuration["SUPER_USER_EMAIL"] ?? "superadmin@ligafutbol.com");
            AddParameter(command, "username", configuration["SUPER_USER_USERNAME"] ?? "superadmin");
            return await command.ExecuteScalarAsync(cancellationToken) is true;
        }
        finally
        {
            if (closeConnection && connection.State != System.Data.ConnectionState.Closed)
            {
                await connection.CloseAsync();
            }
        }
    }

    private static void AddParameter(System.Data.Common.DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }

    private static async Task WarmupPersistenceAsync(
        LigaFutbolDbContext db,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var email = (configuration["SUPER_USER_EMAIL"] ?? "superadmin@ligafutbol.com").Trim().ToLowerInvariant();
        var username = (configuration["SUPER_USER_USERNAME"] ?? "superadmin").Trim().ToLowerInvariant();

        _ = await db.Usuarios
            .Include(x => x.UsuarioRoles).ThenInclude(x => x.Rol)
            .FirstOrDefaultAsync(x => x.Email == email || x.Username == username, cancellationToken);

        db.ChangeTracker.Clear();
        await db.SaveChangesAsync(cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await transaction.RollbackAsync(cancellationToken);
    }

    private static async Task SeedRolesAsync(LigaFutbolDbContext db, CancellationToken cancellationToken)
    {
        var existingRoles = (await db.Roles
            .AsNoTracking()
            .Select(x => x.Nombre)
            .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var rolNombre in RolSistema.Todos)
        {
            if (existingRoles.Add(rolNombre))
            {
                db.Roles.Add(new Rol
                {
                    Nombre = rolNombre,
                    Descripcion = $"Rol {rolNombre}",
                    Activo = true
                });
            }
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
        }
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
        var existingCodes = (await db.Permisos
            .AsNoTracking()
            .Select(x => x.Codigo)
            .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var module in modules)
        {
            foreach (var action in actions)
            {
                var code = $"{module}.{action}";
                if (existingCodes.Add(code))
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

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
        }

        var superUsuarioId = await db.Roles
            .Where(x => x.Nombre == RolSistema.SuperUsuario)
            .Select(x => x.Id)
            .SingleAsync(cancellationToken);
        var allPermisoIds = await db.Permisos.AsNoTracking().Select(x => x.Id).ToListAsync(cancellationToken);
        var assignedPermissionIds = (await db.RolPermisos
            .AsNoTracking()
            .Where(x => x.RolId == superUsuarioId)
            .Select(x => x.PermisoId)
            .ToListAsync(cancellationToken))
            .ToHashSet();

        foreach (var permisoId in allPermisoIds)
        {
            if (assignedPermissionIds.Add(permisoId))
            {
                db.RolPermisos.Add(new RolPermiso { RolId = superUsuarioId, PermisoId = permisoId });
            }
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<Usuario> SeedSuperUserAsync(
        LigaFutbolDbContext db,
        IConfiguration configuration,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken)
    {
        var email = (configuration["SUPER_USER_EMAIL"] ?? "superadmin@ligafutbol.com").Trim().ToLowerInvariant();
        var username = (configuration["SUPER_USER_USERNAME"] ?? "superadmin").Trim().ToLowerInvariant();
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
            return user;
        }

        if (user.UsuarioRoles.All(x => x.RolId != superRole.Id))
        {
            user.UsuarioRoles.Add(new UsuarioRol { UsuarioId = user.Id, RolId = superRole.Id });
            await db.SaveChangesAsync(cancellationToken);
        }

        return user;
    }

    private static async Task SeedReportsAsync(LigaFutbolDbContext db, CancellationToken cancellationToken)
    {
        var reports = new[]
        {
            ("PARTIDOS_TORNEO", "Reporte de partidos por torneo", "Partidos"),
            ("GOLES_JUGADOR", "Reporte de goles por jugador", "Estadisticas"),
            ("GOLES_EQUIPO", "Reporte de goles por equipo", "Estadisticas"),
            ("TARJETAS", "Reporte de tarjetas", "Sanciones"),
            ("SANCIONES", "Reporte de sanciones", "Sanciones"),
            ("TABLA_POSICIONES", "Reporte de tabla de posiciones", "Estadisticas"),
            ("VOCALIAS", "Reporte de vocalias", "Vocalia"),
            ("ARBITRAJE", "Reporte de arbitraje", "Arbitraje"),
            ("LOGS_INGRESO", "Reporte de logs de ingreso", "Logs"),
            ("AUDITORIA", "Reporte de auditoria", "Logs")
        };
        var existingCodes = (await db.Reportes
            .AsNoTracking()
            .Select(x => x.Codigo)
            .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (codigo, nombre, modulo) in reports)
        {
            if (existingCodes.Add(codigo))
            {
                db.Reportes.Add(new Reporte
                {
                    Codigo = codigo,
                    Nombre = nombre,
                    Descripcion = nombre,
                    Modulo = modulo,
                    Activo = true
                });
            }
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task SeedDemoLeagueAsync(LigaFutbolDbContext db, Guid superUserId, CancellationToken cancellationToken)
    {
        if (await db.Torneos.AnyAsync(cancellationToken))
        {
            return;
        }

        var torneo = new Torneo
        {
            Nombre = "Torneo Apertura Demo",
            Descripcion = "Torneo de prueba para validar el sistema",
            FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow.Date),
            Activo = true,
            CreatedBy = superUserId
        };

        var local = new Equipo { Torneo = torneo, Nombre = "Atletico Central", Siglas = "AC", ColorPrincipal = "#1f7a5d", CreatedBy = superUserId };
        var visitante = new Equipo { Torneo = torneo, Nombre = "Deportivo Norte", Siglas = "DN", ColorPrincipal = "#264c7c", CreatedBy = superUserId };

        db.Torneos.Add(torneo);
        db.Equipos.AddRange(local, visitante);
        db.Jugadores.AddRange(
            new Jugador { Equipo = local, NombreCompleto = "Carlos Mendoza", NumeroCamiseta = 9, Posicion = "Delantero", CreatedBy = superUserId },
            new Jugador { Equipo = local, NombreCompleto = "Luis Andrade", NumeroCamiseta = 5, Posicion = "Defensa", CreatedBy = superUserId },
            new Jugador { Equipo = visitante, NombreCompleto = "Marco Salazar", NumeroCamiseta = 10, Posicion = "Volante", CreatedBy = superUserId },
            new Jugador { Equipo = visitante, NombreCompleto = "Diego Paredes", NumeroCamiseta = 1, Posicion = "Arquero", CreatedBy = superUserId });
        db.Partidos.Add(new Partido
        {
            Torneo = torneo,
            EquipoLocal = local,
            EquipoVisitante = visitante,
            FechaProgramada = DateTime.UtcNow.AddDays(7),
            Cancha = "Cancha Principal",
            CreatedBy = superUserId
        });
        db.UsuarioTorneos.Add(new UsuarioTorneo { UsuarioId = superUserId, Torneo = torneo, RolContextual = RolSistema.SuperUsuario });

        await db.SaveChangesAsync(cancellationToken);
    }
}
