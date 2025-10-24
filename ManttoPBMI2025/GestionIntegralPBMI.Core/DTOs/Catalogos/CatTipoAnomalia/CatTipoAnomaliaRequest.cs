using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion
{
    public class CatTipoAnomaliaRequest
    {
        public string DescripcionTipoAnomalia { get; set; } = string.Empty;
        public int IdClasificacion { get; set; }

    }

}
