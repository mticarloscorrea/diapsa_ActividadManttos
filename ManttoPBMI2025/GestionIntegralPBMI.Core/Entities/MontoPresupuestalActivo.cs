using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class MontoPresupuestalActivo
{
    public long IdMontoPresupuestal { get; set; }

    public int? IdActivoProduccion { get; set; }

    public int? anio { get; set; }

    public decimal? montopresupuestal { get; set; }

    public virtual CAT_ACTIVO_PRODUCCION? IdActivoProduccionNavigation { get; set; }
}
