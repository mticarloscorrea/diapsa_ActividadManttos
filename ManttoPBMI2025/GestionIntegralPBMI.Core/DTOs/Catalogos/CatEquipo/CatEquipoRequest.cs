using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo
{
    public class CatEquipoRequest
    {
        public string NumeroSAPEquipo { get; set; } = null!;

        public string DescripcionEquipo { get; set; } = null!;
        public string? TagEquipo { get; set; }
        public string? CondicionOperativa { get; set; }
        public int? IdTipoEquipo { get; set; }
        public int? IdActivoProduccion { get; set; }
        public int? IdInstalacion { get; set; }
        public string UsuarioCreacion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
    }
}
