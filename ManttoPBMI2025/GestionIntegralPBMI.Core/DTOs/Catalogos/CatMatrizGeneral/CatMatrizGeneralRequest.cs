using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatMatrizGeneral
{
    public class CatMatrizGeneralRequest
    {
        public string Prog { get; set; } = string.Empty;
        public string TipoObjeto { get; set; } = string.Empty;
        public string ClaseActividadSAP { get; set; } = string.Empty;
        public string ClaseOrdenPref { get; set; } = string.Empty;
        public int IdTipoMantenimiento { get; set; }

    }

}
