using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Rol : AuditableEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public ICollection<UsuarioRol> UsuarioRoles { get; set; } = [];
    public ICollection<RolPermiso> RolPermisos { get; set; } = [];
}

