using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class PRONOSTICO
{
    public int ID_Pronostico { get; set; }

    public int? TipoCalculoId { get; set; }

    public int? TipoCargaArchivoId { get; set; }

    public string? Programado { get; set; }

    public int? ProgramadoAnios { get; set; }

    public int? ProgramaFinanciero { get; set; }

    public int? TipoProgramaId { get; set; }

    public bool PlantillaSIPOM { get; set; }

    public string? Folio { get; set; }

    public string? UT_INSTALACION { get; set; }

    public int? InstalacionId { get; set; }

    public string? INSTALACION { get; set; }

    public string? DUCTO { get; set; }

    public int? TipoEquipoId { get; set; }

    public string? TIPO_EQUIPO { get; set; }

    public string? NO_EQUIPO { get; set; }

    public int? EquipoId { get; set; }

    public string? EQUIPO { get; set; }

    public int? TipoMantenimientoId { get; set; }

    public string? TIPO_MANTENIMIENTO { get; set; }

    public string? CLAVE_SAP { get; set; }

    public string? CLASE_ACTIVIDAD { get; set; }

    public int? ActividadId { get; set; }

    public string? ACTIVIDAD { get; set; }

    public string? UNIDADES { get; set; }

    public string? DESCRIPCION_PRECIO { get; set; }

    public decimal? PRECIO { get; set; }

    public int? FrecuenciaId { get; set; }

    public string? FRECUENCIA { get; set; }

    public DateOnly? FECHA_INICIO { get; set; }

    public int? ANIO { get; set; }

    public decimal? FIS_ENE_PROG { get; set; }

    public decimal? FIS_ENE_REAL { get; set; }

    public decimal? FIS_FEB_PROG { get; set; }

    public decimal? FIS_FEB_REAL { get; set; }

    public decimal? FIS_MAR_PROG { get; set; }

    public decimal? FIS_MAR_REAL { get; set; }

    public decimal? FIS_ABR_PROG { get; set; }

    public decimal? FIS_ABR_REAL { get; set; }

    public decimal? FIS_MAY_PROG { get; set; }

    public decimal? FIS_MAY_REAL { get; set; }

    public decimal? FIS_JUN_PROG { get; set; }

    public decimal? FIS_JUN_REAL { get; set; }

    public decimal? FIS_JUL_PROG { get; set; }

    public decimal? FIS_JUL_REAL { get; set; }

    public decimal? FIS_AGO_PROG { get; set; }

    public decimal? FIS_AGO_REAL { get; set; }

    public decimal? FIS_SEP_PROG { get; set; }

    public decimal? FIS_SEP_REAL { get; set; }

    public decimal? FIS_OCT_PROG { get; set; }

    public decimal? FIS_OCT_REAL { get; set; }

    public decimal? FIS_NOV_PROG { get; set; }

    public decimal? FIS_NOV_REAL { get; set; }

    public decimal? FIS_DIC_PROG { get; set; }

    public decimal? FIS_DIC_REAL { get; set; }

    public decimal? TOTAL_FIS_PROG { get; set; }

    public decimal? TOTAL_FIS_REAL { get; set; }

    public decimal? FIN_ENE_PROG { get; set; }

    public decimal? FIN_ENE_REAL { get; set; }

    public decimal? FIN_FEB_PROG { get; set; }

    public decimal? FIN_FEB_REAL { get; set; }

    public decimal? FIN_MAR_PROG { get; set; }

    public decimal? FIN_MAR_REAL { get; set; }

    public decimal? FIN_ABR_PROG { get; set; }

    public decimal? FIN_ABR_REAL { get; set; }

    public decimal? FIN_MAY_PROG { get; set; }

    public decimal? FIN_MAY_REAL { get; set; }

    public decimal? FIN_JUN_PROG { get; set; }

    public decimal? FIN_JUN_REAL { get; set; }

    public decimal? FIN_JUL_PROG { get; set; }

    public decimal? FIN_JUL_REAL { get; set; }

    public decimal? FIN_AGO_PROG { get; set; }

    public decimal? FIN_AGO_REAL { get; set; }

    public decimal? FIN_SEP_PROG { get; set; }

    public decimal? FIN_SEP_REAL { get; set; }

    public decimal? FIN_OCT_PROG { get; set; }

    public decimal? FIN_OCT_REAL { get; set; }

    public decimal? FIN_NOV_PROG { get; set; }

    public decimal? FIN_NOV_REAL { get; set; }

    public decimal? FIN_DIC_PROG { get; set; }

    public decimal? FIN_DIC_REAL { get; set; }

    public decimal? TOTAL_FIN_PROG { get; set; }

    public decimal? TOTAL_FIN_REAL { get; set; }

    public string? AREA_EJECUTORA { get; set; }

    public string? DESCRIPCION_DE_ACTIVIDAD { get; set; }

    public string? OBSERVACIONES { get; set; }

    public string? NUM_DE_CONTRATO { get; set; }

    public string? ANOMALIA_HALLAZGO { get; set; }

    public string? TIPO { get; set; }

    public string? AGRUPADOR { get; set; }

    public int? ANIO_HALLAZGO { get; set; }

    public string? FOLIO_HALLAZGO { get; set; }

    public string? NUM_DE_CONTRATO_REAL { get; set; }

    public string? DES_REGION { get; set; }

    public int? ActivoId { get; set; }

    public string? ACTIVO { get; set; }

    public int? SubdireccionId { get; set; }

    public string? DES_SUBDIRECCION { get; set; }

    public string? ADMINISTRADOR_POR { get; set; }

    public string? OBSERVACIONES_REAL { get; set; }

    public string? EVALUAR { get; set; }

    public string? PRIORIDAD { get; set; }

    public string? DESCRIPCION_HALLAZGO { get; set; }

    public string? GRUPO { get; set; }

    public string? TIPO_HALLAZGO { get; set; }

    public string? CATEGORIAL { get; set; }

    public string? INSTALACION_DESINCORPORADA { get; set; }

    public int? INSTALACION_ANIO_DESIN { get; set; }

    public string? EQUIPO_DESINCORPORADO { get; set; }

    public int? EQUIPO_ANIO_DESIN { get; set; }

    public string? BDI { get; set; }

    public string? ESCENARIO { get; set; }

    public string? HashFrecuencia { get; set; }

    public string? HashCompleta { get; set; }

    public virtual EQUIPO? Equipo { get; set; }

    public virtual CAT_FRECUENCIum? Frecuencia { get; set; }

    public virtual CAT_INSTALACIONE? Instalacion { get; set; }

    public virtual ICollection<PRONOSTICO_DETALLE> PRONOSTICO_DETALLEs { get; set; } = new List<PRONOSTICO_DETALLE>();

    public virtual CAT_SUBDIRECCION? Subdireccion { get; set; }

    public virtual CAT_TipoCalculo? TipoCalculo { get; set; }

    public virtual CAT_TipoCargaArchivo? TipoCargaArchivo { get; set; }

    public virtual CAT_TIPOS_EQUIPO? TipoEquipo { get; set; }
}
