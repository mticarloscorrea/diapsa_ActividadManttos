using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_TIPOS_ANOMALIAS
{
    public int idTipoAnomalia { get; set; }

    public string descripcionTiposAnomalias { get; set; } = null!;

    public int idClasificacionActividad { get; set; }

    public virtual CAT_CLASIFICACIONES_ACTIVIDADE idClasificacionActividadNavigation { get; set; } = null!;
}
