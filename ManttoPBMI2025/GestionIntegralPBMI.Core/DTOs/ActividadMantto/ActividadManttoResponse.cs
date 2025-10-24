using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.ActividadMantto
{
    public class ActividadManttoResponse
    {
        public string ClaveActivo { get; set; }
        public string DescripcionActivo { get; set; }
        public string IdInstalacionUT { get; set; }
        public string DescripcionInstalacionSAP { get; set; }
        public string NumeroSAPEquipo { get; set; }
        public string DescripcionTipoEquipo { get; set; }
        public string DescripcionEquipo { get; set; }
        public string DescripcionTipoMantenimiento { get; set; }
        public string DescripcionActividadPrincipal { get; set; }
        public string DescripcionSubactividad { get; set; }
        public string ANIO { get; set; }
        public decimal? PRECIO_UNIT_ADM { get; set; }
        public  string FRECUENCIA { get; set; }
        public DateTime? FECHA_INICIO { get; set; }
        public DateTime? FechaCorregido { get; set; }
        public DateTime? FECHA_CALCULO { get; set; }
        public string PERIODO_CALCULADO { get; set; }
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
        public string? ENE_MANTTO { get; set; }
        public string? FEB_MANTTO { get; set; }
        public string? MAR_MANTTO { get; set; }
        public string? ABR_MANTTO { get; set; }
        public string? MAY_MANTTO { get; set; }
        public string? JUN_MANTTO { get; set; }
        public string? JUL_MANTTO { get; set; }
        public string? AGO_MANTTO { get; set; }
        public string? SEP_MANTTO { get; set; }
        public string? OCT_MANTTO { get; set; }
        public string? NOV_MANTTO { get; set; }
        public string? DIC_MANTTO { get; set; }
    }
}
