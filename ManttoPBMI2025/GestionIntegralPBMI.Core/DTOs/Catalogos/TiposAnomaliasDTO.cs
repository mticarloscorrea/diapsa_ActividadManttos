using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos
{
   
    public class TiposAnomaliasDto
    {
        public List<ClasificacionesDto> Clasificaciones { get; set; } = new();
    }

    public class ClasificacionesDto
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
    }
}
