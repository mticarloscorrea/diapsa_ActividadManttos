using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class ACTIVIDADES_PBMI_DETALLE
{
    public int idDetalle { get; set; }

    public int? idActividadPBMI { get; set; }

    public int? anioEjecucion { get; set; }

    public int? periodoCalculado { get; set; }

    public double? precioUnit { get; set; }

    public int? idFrecuencia { get; set; }

    public string? frecuenciaDescGAM { get; set; }

    public string? tipoFrecuencia { get; set; }

    public int? prioridadFrecuencia { get; set; }

    public double? valorFrecuencia { get; set; }

    public DateOnly? fechaActividadReal { get; set; }

    public DateOnly? fechaActividadCorregida { get; set; }

    public string? FIS_ENE_PROG { get; set; }

    public string? FIS_FEB_PROG { get; set; }

    public string? FIS_MAR_PROG { get; set; }

    public string? FIS_ABR_PROG { get; set; }

    public string? FIS_MAY_PROG { get; set; }

    public string? FIS_JUN_PROG { get; set; }

    public string? FIS_JUL_PROG { get; set; }

    public string? FIS_AGO_PROG { get; set; }

    public string? FIS_SEP_PROG { get; set; }

    public string? FIS_OCT_PROG { get; set; }

    public string? FIS_NOV_PROG { get; set; }

    public string? FIS_DIC_PROG { get; set; }

    public string? FIS_ENE_REAL { get; set; }

    public string? FIS_FEB_REAL { get; set; }

    public string? FIS_MAR_REAL { get; set; }

    public string? FIS_ABR_REAL { get; set; }

    public string? FIS_MAY_REAL { get; set; }

    public string? FIS_JUN_REAL { get; set; }

    public string? FIS_JUL_REAL { get; set; }

    public string? FIS_AGO_REAL { get; set; }

    public string? FIS_SEP_REAL { get; set; }

    public string? FIS_OCT_REAL { get; set; }

    public string? FIS_NOV_REAL { get; set; }

    public string? FIS_DIC_REAL { get; set; }

    public int? FIS_TOTAL_REAL { get; set; }

    public int? FIS_TOTAL_PROG { get; set; }

    public double? FIN_ENE_PROG { get; set; }

    public double? FIN_FEB_PROG { get; set; }

    public double? FIN_MAR_PROG { get; set; }

    public double? FIN_ABR_PROG { get; set; }

    public double? FIN_MAY_PROG { get; set; }

    public double? FIN_JUN_PROG { get; set; }

    public double? FIN_JUL_PROG { get; set; }

    public double? FIN_AGO_PROG { get; set; }

    public double? FIN_SEP_PROG { get; set; }

    public double? FIN_OCT_PROG { get; set; }

    public double? FIN_NOV_PROG { get; set; }

    public double? FIN_DIC_PROG { get; set; }

    public double? FIN_ENE_REAL { get; set; }

    public double? FIN_FEB_REAL { get; set; }

    public double? FIN_MAR_REAL { get; set; }

    public double? FIN_ABR_REAL { get; set; }

    public double? FIN_MAY_REAL { get; set; }

    public double? FIN_JUN_REAL { get; set; }

    public double? FIN_JUL_REAL { get; set; }

    public double? FIN_AGO_REAL { get; set; }

    public double? FIN_SEP_REAL { get; set; }

    public double? FIN_OCT_REAL { get; set; }

    public double? FIN_NOV_REAL { get; set; }

    public double? FIN_DIC_REAL { get; set; }

    public double? FIN_TOTAL_PROG { get; set; }

    public double? FIN_TOTAL_REAL { get; set; }
}
