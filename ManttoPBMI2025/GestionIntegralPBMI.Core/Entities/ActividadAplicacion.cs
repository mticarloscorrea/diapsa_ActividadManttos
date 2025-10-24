using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class ActividadAplicacion
{
    public int ActividadFrecuenciaID { get; set; }

    public int TipoActivoID { get; set; }

    public bool Aplica { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ActividadFrecuencium ActividadFrecuencia { get; set; } = null!;

    public virtual CatTipoActivoMantenimiento TipoActivo { get; set; } = null!;
}
