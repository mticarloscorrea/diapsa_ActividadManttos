using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos
{

    public class MatrizGeneralDto
    {
        public List<TipoMantenimientoDto> TiposMantenimientos { get; set; } = new();
        public List<string> TipoObjeto { get; set; } = new();
        public List<string> ClaseActividad { get; set; } = new();

        public List<string> ClaseOrden { get; set; } = new();

    }

    public class TipoMantenimientoDto
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
    }
}
