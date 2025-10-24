using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion
{
    public class CatInstalacionRequest
    {
        public string IdInstalacionUT { get; set; } = string.Empty;
        public int IdActivo { get; set; }
        public string DescripcionInstalacionSAP { get; set; } = string.Empty;
        public string? NombreCortoInstalacion { get; set; }
        public string? Proceso { get; set; }
        public string? TipoInstalacion { get; set; }
        public string? CondicionOperativa { get; set; }
        public string? EntidadFederativa { get; set; }
        public string? Latitud { get; set; }
        public string? Longitud { get; set; }
        public string? QuienAdministra { get; set; }
    }

}
