using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion
{
    public class ActividadPBMIResponse
    {
        public int IdActividadPBMI { get; set; }
        public int IdActivoProduccion { get; set; }
        public string? DescripcionActivo { get; set; }
        public int IdInstalacion { get; set; }
        public string? IdInstalacionUT { get; set; }
        public string? DescripcionInstalacion { get; set; }
        public string? GrupoInstalacion { get; set; }
        public int? AnioEjecucion { get; set; }
        public string? DescripcionPot { get; set; }
        public string? NumeroSAPEquipo { get; set; }
        public string? DescripcionEquipo { get; set; }
        public string? TagEquipo { get; set; }
        public string? CondicionOperativa { get; set; }
        public string? NumeroSAPInferior { get; set; }
        public string? DescripcionEquipoInferior { get; set; }
        public int IdTipoEquipo { get; set; }
        public string? DescripcionTipoEquipo { get; set; }
        public int IdTipoMantenimiento { get; set; }
        public string? DescripcionTipoMantenimiento { get; set; }
        public int IdEspecialidad { get; set; }
        public string? DescripcionEspecialidad { get; set; }
        public string? PlanSAP { get; set; }
        public int IdClasificacionActividad { get; set; }
        public string? DescripcionClasificacionActividad { get; set; }
        public int? IdTipoAnomalia { get; set; }
        public string? DescripcionTipoAnomalia { get; set; }
        public int IdSubclasificacionActividad { get; set; }
        public string? DescripcionSubclasificacionActividad { get; set; }
        public int? IdActividadPrincipal { get; set; }
        public string? DescripcionActividadPrincipal { get; set; }
        public int? IdSubActividad { get; set; }
        public string? DescripcionSubActividad { get; set; }
        public string? DescripcionAmpliada { get; set; }
        public string? ClavePrograma { get; set; }
        public string? DescripcionInstalacionK { get; set; }
        public int? HorasHombreActividad { get; set; }
        public string? DescripcionActividadGAE { get; set; }
        public string? FechaUltimoMantenimiento { get; set; }
        public string? FrecuenciaDescGam { get; set; }
    }

}
