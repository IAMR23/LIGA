using LigaFutbol.Domain.Common;

namespace LigaFutbol.Domain.Entities;

public sealed class Permiso : AuditableEntity
{
    public string Modulo { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public ICollection<RolPermiso> RolPermisos { get; set; } = [];
}

