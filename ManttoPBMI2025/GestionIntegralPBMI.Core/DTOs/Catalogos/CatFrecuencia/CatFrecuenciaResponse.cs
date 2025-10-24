using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatFrecuencia
{
    public class CatFrecuenciaResponse
    {
        public int IdFrecuencia { get; set; }
        public string? Frecuencia { get; set; }
        public decimal? FrecuenciaDecimal { get; set; }
        public string? FrecuenciaDescGAM { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
    }
}
