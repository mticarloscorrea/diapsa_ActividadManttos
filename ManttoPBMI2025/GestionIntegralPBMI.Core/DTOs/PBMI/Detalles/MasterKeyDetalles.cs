using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.PBMI.Detalles
{
    public class MasterKeyDetalles
    {
        public int ejercicioCalculo { get; set; }
        public DateOnly fechaBase { get; set; }
        public double costo { get; set; }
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
        public double? FIN_TOTAL_PROG { get; set; }

        public List<ACTIVIDADES_PBMI_DETALLE> detallesActividades { get; set; }

    }
}
