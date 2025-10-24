using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.ActividadMantto
{
  
    public sealed class TipoActivoCheckDto
    {
        public int TipoActivoID { get; set; }
        public string Nombre { get; set; } = "";
        public bool Aplica { get; set; }
    }
}
