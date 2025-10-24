using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class ACTIVIDADES_DETALLE
{
    public long ID_ACTIVIDADDETALLE { get; set; }

    public long IdActividadesMaestro { get; set; }

    public bool? BLOQUEADO { get; set; }

    public string? ANIO { get; set; }

    public string? ANIO_CALCULADO { get; set; }

    public DateTime? FECHA_CALCULO { get; set; }

    public DateOnly? FECHA_CORREGIDA { get; set; }

    public string? PERIODO_CALCULADO { get; set; }

    public string? UNIDADES { get; set; }

    public decimal? PRECIO_UNIT_ADM { get; set; }

    public decimal? PRECIO_UNIT_TER { get; set; }

    public decimal? PRECIO_CONTRATO { get; set; }

    public int? NO_VECES { get; set; }

    public decimal? ENE_PESOS { get; set; }

    public decimal? FEB_PESOS { get; set; }

    public decimal? MAR_PESOS { get; set; }

    public decimal? ABR_PESOS { get; set; }

    public decimal? MAY_PESOS { get; set; }

    public decimal? JUN_PESOS { get; set; }

    public decimal? JUL_PESOS { get; set; }

    public decimal? AGO_PESOS { get; set; }

    public decimal? SEP_PESOS { get; set; }

    public decimal? OCT_PESOS { get; set; }

    public decimal? NOV_PESOS { get; set; }

    public decimal? DIC_PESOS { get; set; }

    public DateOnly? ENE_MANTTO { get; set; }

    public DateOnly? FEB_MANTTO { get; set; }

    public DateOnly? MAR_MANTTO { get; set; }

    public DateOnly? ABR_MANTTO { get; set; }

    public DateOnly? MAY_MANTTO { get; set; }

    public DateOnly? JUN_MANTTO { get; set; }

    public DateOnly? JUL_MANTTO { get; set; }

    public DateOnly? AGO_MANTTO { get; set; }

    public DateOnly? SEP_MANTTO { get; set; }

    public DateOnly? OCT_MANTTO { get; set; }

    public DateOnly? NOV_MANTTO { get; set; }

    public DateOnly? DIC_MANTTO { get; set; }

    public decimal? ENE_PESOSCONTRATO { get; set; }

    public decimal? FEB_PESOSCONTRATO { get; set; }

    public decimal? MAR_PESOSCONTRATO { get; set; }

    public decimal? ABR_PESOSCONTRATO { get; set; }

    public decimal? MAY_PESOSCONTRATO { get; set; }

    public decimal? JUN_PESOSCONTRATO { get; set; }

    public decimal? JUL_PESOSCONTRATO { get; set; }

    public decimal? AGO_PESOSCONTRATO { get; set; }

    public decimal? SEP_PESOSCONTRATO { get; set; }

    public decimal? OCT_PESOSCONTRATO { get; set; }

    public decimal? NOV_PESOSCONTRATO { get; set; }

    public decimal? DIC_PESOSCONTRATO { get; set; }

    public virtual ACTIVIDADES_MANTTO IdActividadesMaestroNavigation { get; set; } = null!;
}
