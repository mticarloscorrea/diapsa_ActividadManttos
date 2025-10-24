using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_TIPOS_EQUIPO
{
    public int IdTipoEquipo { get; set; }

    public string DescripcionTipoEquipo { get; set; } = null!;

    public string? CodigoTipoEquipo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<Actividad> Actividads { get; set; } = new List<Actividad>();

    public virtual ICollection<EQUIPO> EQUIPOs { get; set; } = new List<EQUIPO>();
}
