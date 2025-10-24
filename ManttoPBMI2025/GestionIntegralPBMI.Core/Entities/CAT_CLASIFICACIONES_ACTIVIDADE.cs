using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_CLASIFICACIONES_ACTIVIDADE
{
    public int idClasificacionActividad { get; set; }

    public string descripcionClasificacionActividad { get; set; } = null!;

    public int tieneAnomalia { get; set; }

    public virtual ICollection<CAT_TIPOS_ANOMALIAS> CAT_TIPOS_ANOMALIASes { get; set; } = new List<CAT_TIPOS_ANOMALIAS>();
}
