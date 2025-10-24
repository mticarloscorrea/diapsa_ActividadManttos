using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatActivoProduccion
{
    public class CatActivoProduccionRequest
    {
        public string Clave { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int ClaveSubdireccion { get; set; }
    }
}
