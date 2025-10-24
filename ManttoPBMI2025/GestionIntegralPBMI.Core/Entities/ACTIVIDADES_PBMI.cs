using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class ACTIVIDADES_PBMI
{
    public int idActividadPBMI { get; set; }

    public int? autorizacion { get; set; }

    public int? idActivoProduccion { get; set; }

    public string? masterKey { get; set; }

    public string? claveActivo { get; set; }

    public string? DescripcionActivo { get; set; }

    public int? idSubdireccion { get; set; }

    public int? idInstalacion { get; set; }

    public string? idInstalacionUT { get; set; }

    public string? descripcionInstalacionSAP { get; set; }

    public int? idGrupoInstalacion { get; set; }

    public string? descripcionGrupoInstalacion { get; set; }

    public int? anioEjecucion { get; set; }

    public int? idPot { get; set; }

    public string? descripcionPot { get; set; }

    public DateOnly? fechaAutorizacion { get; set; }

    public int? idEquipo { get; set; }

    public string? numeroSAPEquipo { get; set; }

    public string? descripcionEquipo { get; set; }

    public string? tagEquipo { get; set; }

    public string? condicionOperativa { get; set; }

    public string? numeroSAPinferior { get; set; }

    public string? descripcionEquipoInferior { get; set; }

    public int? idTipoEquipo { get; set; }

    public string? descripcionTipoEquipo { get; set; }

    public int? idTipoMantenimiento { get; set; }

    public string? descripcionTipoMantenimiento { get; set; }

    public int? idEspecialidad { get; set; }

    public string? descripcionEspecialidad { get; set; }

    public string? planSAP { get; set; }

    public int? idClasificacionActividad { get; set; }

    public string? descripcionClasificacionActividad { get; set; }

    public int? idTipoAnomalia { get; set; }

    public string? descripcionTipoAnomaria { get; set; }

    public int? idSubclasificacionActividad { get; set; }

    public string? descripcionSubclasificacionActividad { get; set; }

    public string? colorCriticicad { get; set; }

    public string? actividadMeta { get; set; }

    public string? supervisorActividad { get; set; }

    public int? idActividadPrincipal { get; set; }

    public string? descripcionActividadPrincipal { get; set; }

    public int? idSubactividad { get; set; }

    public string? descripcionSubActividad { get; set; }

    public string? descripcionAmpliada { get; set; }

    public int? idPrograma { get; set; }

    public string? clavePrograma { get; set; }

    public string? programaPresupuestario { get; set; }

    public string? descripcionResponsableActividad { get; set; }

    public int? idResponsableContrato { get; set; }

    public string? DescripcionResponsableContrato { get; set; }

    public int? idInstralacionK { get; set; }

    public string? descripcionInstalacionK { get; set; }

    public int? horasHombreActividad { get; set; }

    public string? idActividadGAE { get; set; }

    public string? descripcionActividadGAE { get; set; }

    public DateOnly? fechaUltimoMantenimientoRealizado { get; set; }

    public DateOnly? fechaUltimoMantenimientoIntegridad { get; set; }

    public DateOnly? fechaUltimoMantenimientoRiesgo { get; set; }

    public DateOnly? fechaInicioActividadProgramada { get; set; }

    public DateOnly? fechaInicioActividadReal { get; set; }

    public DateOnly? fechaTerminoActividad { get; set; }

    public int? idFrecuencia { get; set; }

    public string? frecuenciaDescGAM { get; set; }

    public string? tipoFrecuencia { get; set; }

    public int? prioridadFrecuencia { get; set; }

    public double? valorFrecuencia { get; set; }

    public int? idContrato { get; set; }

    public string? numeroContrato { get; set; }

    public int? idEstatusContrato { get; set; }

    public string? estatusContrato { get; set; }

    public DateOnly? fechaTerminoContractual { get; set; }

    public string? numeroIniciativa { get; set; }

    public int? idResponsableContratoAdecuado { get; set; }

    public string? DescripcionResponsableContratoAdecuado { get; set; }

    public int? idContratoAdecuado { get; set; }

    public string? numeroContratoAdecuado { get; set; }

    public int? idEstatusContratoAdecuado { get; set; }

    public string? estatusContratoAdecuado { get; set; }

    public DateOnly? fechaTerminoContractualAdecuado { get; set; }

    public string? numeroIniciativaAdecuado { get; set; }

    public double? costoUnidatioActividadAdecuado { get; set; }

    public string? nomenclaturaCSU { get; set; }

    public int? idFaseObra { get; set; }

    public string? descripcionFaseObra { get; set; }

    public string? tipoObra { get; set; }

    public string? intervencionPozo { get; set; }

    public double? costoUnidatioActividad { get; set; }

    public double? costoMaterialesRefacciones { get; set; }

    public double? costosMaterialesHerramientas { get; set; }

    public double? costosMaterialesEquipos { get; set; }

    public double? costosMateriaesOtos { get; set; }

    public double? costosEjecucionAdministracion { get; set; }

    public double? costosEjecucionContratos { get; set; }

    public double? costosEjecucionOtros { get; set; }

    public double? costosIndirectos { get; set; }

    public double? costosTotalMX { get; set; }

    public double? precioUnitAdm { get; set; }

    public double? precioUnitTer { get; set; }

    public int? idUnidad { get; set; }

    public string? claveUnidad { get; set; }

    public string? descripcionUnidad { get; set; }

    public double? volumenUnidad { get; set; }

    public double? FIS_ENE_VOL_PROG { get; set; }

    public double? FIS_FEB_VOL_PROG { get; set; }

    public double? FIS_MAR_VOL_PROG { get; set; }

    public double? FIS_ABR_VOL_PROG { get; set; }

    public double? FIS_MAY_VOL_PROG { get; set; }

    public double? FIS_JUN_VOL_PROG { get; set; }

    public double? FIS_JUL_VOL_PROG { get; set; }

    public double? FIS_AGO_VOL_PROG { get; set; }

    public double? FIS_SEP_VOL_PROG { get; set; }

    public double? FIS_OCT_VOL_PROG { get; set; }

    public double? FIS_NOV_VOL_PROG { get; set; }

    public double? FIS_DIC_VOL_PROG { get; set; }

    public double? FIS_ENE_VOL_REAL { get; set; }

    public double? FIS_FEB_VOL_REAL { get; set; }

    public double? FIS_MAR_VOL_REAL { get; set; }

    public double? FIS_ABR_VOL_REAL { get; set; }

    public double? FIS_MAY_VOL_REAL { get; set; }

    public double? FIS_JUN_VOL_REAL { get; set; }

    public double? FIS_JUL_VOL_REAL { get; set; }

    public double? FIS_AGO_VOL_REAL { get; set; }

    public double? FIS_SEP_VOL_REAL { get; set; }

    public double? FIS_OCT_VOL_REAL { get; set; }

    public double? FIS_NOV_VOL_REAL { get; set; }

    public double? FIS_DIC_VOL_REAL { get; set; }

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
