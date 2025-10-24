using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_TIPOS_MANTENIMIENTO
{
    public int IdTipoMantenimiento { get; set; }

    public string DescripcionTipoMantenimiento { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<Actividad> Actividads { get; set; } = new List<Actividad>();

    public virtual ICollection<CAT_MATRIZ_GENERAL> CAT_MATRIZ_GENERALs { get; set; } = new List<CAT_MATRIZ_GENERAL>();

    public virtual ICollection<CAT_SUBACTIVIDADE> CAT_SUBACTIVIDADEs { get; set; } = new List<CAT_SUBACTIVIDADE>();
}
