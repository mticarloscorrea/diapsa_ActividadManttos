using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class ACTIVIDADES_INSTALACIONE
{
    public int ID_ACTIVIDAD_INSTALACION { get; set; }

    public bool? AUTORIZADO { get; set; }

    public int? ID_SUBDIRECCION { get; set; }

    public string? DENOMINACION_SUBDIRECCION { get; set; }

    public int? ID_ACTIVO_PRODUCCION { get; set; }

    public string? DENOMINACION_ACTIVO_PRODUCCION { get; set; }

    public string? NOMENCLATURA { get; set; }

    public int? ID_ACTIVO_INSTALACION { get; set; }

    public string? UT_INSTALACION { get; set; }

    public string? DENOMINACION_INSTALACION { get; set; }

    public int? ID_EQUIPO { get; set; }

    public string? TIPO_EQUIPO { get; set; }

    public string? CLAVE_EQUIPO { get; set; }

    public string? DENOMINACION_EQUIPO { get; set; }

    public int? ID_TIPO_MANTENIMIENTO { get; set; }

    public string? TIPO_MANTENIMIENTO { get; set; }

    public string? CLAVE_SAP { get; set; }

    public string? PROGRAMA_PRESUPUESTAL { get; set; }

    public string? CLASE_ACTIVIDAD { get; set; }

    public string? DENOMINACION_ACTIVIDAD { get; set; }

    public string? DENOMINACION_UNIDADES { get; set; }

    public string? DESCRIPCION_PRECIO { get; set; }

    public decimal? PRECIO_ADMIN { get; set; }

    public decimal? PRECIO_PRIV { get; set; }

    public int? ID_FRECUENCIA { get; set; }

    public string? DENOMINACION_FRECUENCIA { get; set; }

    public DateOnly? FECHA_INICIO_MANTENIMIENTO { get; set; }

    public int? ANIO { get; set; }

    public int? FIS_ENE_PROG { get; set; }

    public int? FIS_FEB_PROG { get; set; }

    public int? FIS_MAR_PROG { get; set; }

    public int? FIS_ABR_PROG { get; set; }

    public int? FIS_MAY_PROG { get; set; }

    public int? FIS_JUN_PROG { get; set; }

    public int? FIS_JUL_PROG { get; set; }

    public int? FIS_AGO_PROG { get; set; }

    public int? FIS_SEP_PROG { get; set; }

    public int? FIS_OCT_PROG { get; set; }

    public int? FIS_NOV_PROG { get; set; }

    public int? FIS_DIC_PROG { get; set; }

    public int? FIS_TOTAL_PROG { get; set; }

    public int? FIS_ENE_REAL { get; set; }

    public int? FIS_FEB_REAL { get; set; }

    public int? FIS_MAR_REAL { get; set; }

    public int? FIS_ABR_REAL { get; set; }

    public int? FIS_MAY_REAL { get; set; }

    public int? FIS_JUN_REAL { get; set; }

    public int? FIS_JUL_REAL { get; set; }

    public int? FIS_AGO_REAL { get; set; }

    public int? FIS_SEP_REAL { get; set; }

    public int? FIS_OCT_REAL { get; set; }

    public int? FIS_NOV_REAL { get; set; }

    public int? FIS_DIC_REAL { get; set; }

    public int? FIS_TOTAL_REAL { get; set; }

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

    public double? FIN_TOTAL_PROG { get; set; }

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

    public double? FIN_TOTAL_REAL { get; set; }

    public string? AREA_EJECUTORA { get; set; }

    public string? DESCRIPCION_ACTIVIDAD { get; set; }
}
