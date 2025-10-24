
using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.Core.DTOs.pbmi.Autorizaciones
{
    public class AutorizacionesResponse
    {
        public int idActividadPBMI { get; set; }

        public int? autorizacion { get; set; }

        public int? anioEjecucion { get; set; }

        public DateOnly? fechaAutorizacion { get; set; }

        public int? idActivoProduccion { get; set; }
        public string? ClaveActivoProduccion { get; set; }

        public string? DescripcionActivo { get; set; }

        public int? idSubdireccion { get; set; }

        public string? idInstalacionUT { get; set; }

        public string? descripcionInstalacionSAP { get; set; }

        public int? idEquipo { get; set; }

        public string? numerpSAPEquipo { get; set; }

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

        public string? idActividadGAE { get; set; }

        public string? descripcionActividadGAE { get; set; }

        public int? horasHombreActividad { get; set; }

        public DateOnly? fechaUltimoMantenimientoRealizado { get; set; }

        public DateOnly? fechaInicioActividad { get; set; }

        public DateOnly? fechaTerminoActividad { get; set; }

        public int? idFrecuencia { get; set; }

        public string? frecuenciaDescGAM { get; set; }

        public int? idContrato { get; set; }

        public string? numeroContrato { get; set; }

        public int? idEstatusContrato { get; set; }

        public string? estatusContrato { get; set; }

        public DateOnly? fechaTerminoContractual { get; set; }

        public string? numeroIniciativa { get; set; }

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
}
