using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class ActividadFrecuencium
{
    public int ActividadFrecuenciaID { get; set; }

    public int ActividadID { get; set; }

    public int IdFrecuencia { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual Actividad Actividad { get; set; } = null!;

    public virtual ICollection<ActividadAplicacion> ActividadAplicacions { get; set; } = new List<ActividadAplicacion>();

    public virtual CAT_FRECUENCIum IdFrecuenciaNavigation { get; set; } = null!;
}
