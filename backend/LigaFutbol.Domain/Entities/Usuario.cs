using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Usuario : AuditableEntity
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime? UltimoIngresoAt { get; set; }

    public ICollection<UsuarioRol> UsuarioRoles { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}

