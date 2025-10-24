using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_ACTIVO_PRODUCCION
{
    public int IdActivoProduccion { get; set; }

    public int SubdireccionId { get; set; }

    public string? Clave { get; set; }

    public string DescripcionActivo { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<CAT_INSTALACIONE> CAT_INSTALACIONEs { get; set; } = new List<CAT_INSTALACIONE>();

    public virtual ICollection<EQUIPO> EQUIPOs { get; set; } = new List<EQUIPO>();

    public virtual ICollection<MontoPresupuestalActivo> MontoPresupuestalActivos { get; set; } = new List<MontoPresupuestalActivo>();

    public virtual CAT_SUBDIRECCION Subdireccion { get; set; } = null!;
}
