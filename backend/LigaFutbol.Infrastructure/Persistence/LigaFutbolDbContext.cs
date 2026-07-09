using System.Text.Json;
using LigaFutbol.Application.Common.Interfaces;
using LigaFutbol.Domain.Common;
using LigaFutbol.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LigaFutbol.Infrastructure.Persistence;

public sealed class LigaFutbolDbContext : DbContext
{
    private readonly ICurrentUserService? _currentUserService;
    private readonly IDateTimeService? _dateTimeService;

    public LigaFutbolDbContext(
        DbContextOptions<LigaFutbolDbContext> options,
        ICurrentUserService? currentUserService = null,
        IDateTimeService? dateTimeService = null) : base(options)
    {
        _currentUserService = currentUserService;
        _dateTimeService = dateTimeService;
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<UsuarioRol> UsuarioRoles => Set<UsuarioRol>();
    public DbSet<RolPermiso> RolPermisos => Set<RolPermiso>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<UserLoginLog> UserLoginLogs => Set<UserLoginLog>();
    public DbSet<ErrorLog> ErrorLogs => Set<ErrorLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("uuid-ossp");
        modelBuilder.UseSnakeCaseNames();

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.Username).IsUnique();
            entity.Property(x => x.NombreCompleto).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Username).HasMaxLength(80).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Nombre).IsUnique();
            entity.Property(x => x.Nombre).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Descripcion).HasMaxLength(250);
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.ToTable("permisos");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Codigo).IsUnique();
            entity.Property(x => x.Modulo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Accion).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Codigo).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Descripcion).HasMaxLength(250);
        });

        modelBuilder.Entity<UsuarioRol>(entity =>
        {
            entity.ToTable("usuario_roles");
            entity.HasKey(x => new { x.UsuarioId, x.RolId });
            entity.HasOne(x => x.Usuario).WithMany(x => x.UsuarioRoles).HasForeignKey(x => x.UsuarioId);
            entity.HasOne(x => x.Rol).WithMany(x => x.UsuarioRoles).HasForeignKey(x => x.RolId);
        });

        modelBuilder.Entity<RolPermiso>(entity =>
        {
            entity.ToTable("rol_permisos");
            entity.HasKey(x => new { x.RolId, x.PermisoId });
            entity.HasOne(x => x.Rol).WithMany(x => x.RolPermisos).HasForeignKey(x => x.RolId);
            entity.HasOne(x => x.Permiso).WithMany(x => x.RolPermisos).HasForeignKey(x => x.PermisoId);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.UsuarioId);
            entity.Property(x => x.TokenHash).IsRequired();
            entity.HasOne(x => x.Usuario).WithMany(x => x.RefreshTokens).HasForeignKey(x => x.UsuarioId);
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.ToTable("password_reset_tokens");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).IsRequired();
            entity.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("audit_logs");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.Tabla, x.RegistroId });
            entity.HasIndex(x => x.UsuarioId);
            entity.HasIndex(x => x.CreatedAt);
            entity.Property(x => x.Tabla).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Accion).HasMaxLength(80).IsRequired();
            entity.Property(x => x.ValoresAnteriores).HasColumnType("jsonb");
            entity.Property(x => x.ValoresNuevos).HasColumnType("jsonb");
        });

        modelBuilder.Entity<UserLoginLog>(entity =>
        {
            entity.ToTable("user_login_logs");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.UsuarioId);
            entity.HasIndex(x => x.Success);
            entity.HasIndex(x => x.FechaIngreso);
        });

        modelBuilder.Entity<ErrorLog>(entity =>
        {
            entity.ToTable("error_logs");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.TraceId);
            entity.HasIndex(x => x.CreatedAt);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditFields()
    {
        var utcNow = _dateTimeService?.UtcNow ?? DateTime.UtcNow;
        var userId = _currentUserService?.UserId;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.CreatedBy = userId;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
                entry.Entity.UpdatedBy = userId;
            }
        }
    }

    public static string ToJson(object? value)
    {
        return JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = false });
    }
}

