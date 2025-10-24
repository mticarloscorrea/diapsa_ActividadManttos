using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatFrecuencia
{
    public class CatFrecuenciaRequest
    {
        public string? Frecuencia { get; set; }
        public decimal? FrecuenciaDecimal { get; set; }
        public string? FrecuenciaDescGAM { get; set; }
    }
}
