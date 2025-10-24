using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion
{
    public class CatTipoAnomaliaResponse
    {
        public int IdTipoAnomalia { get; set; }
        public string DescripcionAnomalia { get; set; } = string.Empty;
        public int IdClasificacion { get; set; }
        public string? DescripcionClasificacion { get; set; }
    }

}
