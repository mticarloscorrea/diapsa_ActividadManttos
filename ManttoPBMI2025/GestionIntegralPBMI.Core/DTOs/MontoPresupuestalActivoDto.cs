using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class MontoPresupuestalActivoDto
    {
        public int IdMontoPresupuestal { get; set; }
        public int Anio { get; set; }
        public decimal Montopresupuestal { get; set; }

        // Campo del Activo relacionado
        public string ActivoDescripcion { get; set; } = "";

        public int IdActivoProduccion { get; set; }
        public string DescripcionActivo { get; set; } = "";
    }
}
