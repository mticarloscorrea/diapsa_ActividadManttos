using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatActividadGAE
{
    public class CatActividadGAEResponse
    {
        public int IdActividadGAE { get; set; }
        public string DescripcionActividadGAE { get; set; } = null!;
        public string UsuarioCreacion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
    }
}
