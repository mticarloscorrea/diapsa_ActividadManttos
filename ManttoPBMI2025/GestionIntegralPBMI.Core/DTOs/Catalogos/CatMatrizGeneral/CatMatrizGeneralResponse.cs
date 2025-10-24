using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatMatrizGeneral
{
    public class CatMatrizGeneralResponse
    {
        public int IdMatrizGeneral { get; set; }
        public string prog { get; set; } = null!;
        public string tipoObjeto { get; set; } = null!;
        public string claseActSAP { get; set; } = null!;
        public string claseOrdenPEF { get; set; } = null!;
        public int idTipoMantenimiento { get; set; }
        public string descripcionTipoMantenimiento { get; set; } = string.Empty;
    }

}
