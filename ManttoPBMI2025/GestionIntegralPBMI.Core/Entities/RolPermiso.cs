using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class RolPermiso
{
    public int IdRolPermiso { get; set; }

    public int IdRol { get; set; }

    public int IdPermiso { get; set; }

    public DateTime? FechaAsignacion { get; set; }

    public string? UsuarioCreacion { get; set; }

    public virtual Permiso IdPermisoNavigation { get; set; } = null!;

    public virtual Rol IdRolNavigation { get; set; } = null!;
}
