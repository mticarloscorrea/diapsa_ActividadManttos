using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatActivoProduccion
{
 
    public class CatActivoProduccionResponse
    {
        public int id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int ClaveSubdireccion { get; set; } 
        public string NombreSubdireccion { get; set; } = string.Empty;
        public string UsuarioCreacion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }
}
