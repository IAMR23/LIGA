using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Infrastructure.Audit;
using LigaFutbol.Infrastructure.Auth;
using LigaFutbol.Infrastructure.Logs;
using LigaFutbol.Infrastructure.Persistence;
using LigaFutbol.Infrastructure.Reports;
using LigaFutbol.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace LigaFutbol.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<LigaFutbolDbContext>(options =>
            options.UseNpgsql(BuildConnectionString(configuration)));

        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IErrorLogService, ErrorLogService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddSingleton<IDateTimeService, DateTimeService>();
        services.AddHostedService<DatabaseSeeder>();

        return services;
    }

    private static string BuildConnectionString(IConfiguration configuration)
    {
        var host = configuration["DATABASE_HOST"] ?? "localhost";
        var port = configuration["DATABASE_PORT"] ?? "5432";
        var database = configuration["DATABASE_NAME"] ?? configuration["POSTGRES_DB"] ?? "liga_futbol";
        var user = configuration["DATABASE_USER"] ?? configuration["POSTGRES_USER"] ?? "liga_user";
        var password = configuration["DATABASE_PASSWORD"] ?? configuration["POSTGRES_PASSWORD"] ?? "liga_password";

        var connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = host,
            Port = int.Parse(port),
            Database = database,
            Username = user,
            Password = password,
            Pooling = true
        };

        if (Enum.TryParse<SslMode>(configuration["DATABASE_SSL_MODE"], true, out var sslMode))
        {
            connectionString.SslMode = sslMode;
        }

        return connectionString.ConnectionString;
    }
}
