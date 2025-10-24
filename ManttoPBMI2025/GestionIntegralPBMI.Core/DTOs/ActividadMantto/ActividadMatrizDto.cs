using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.ActividadMantto
{

    public sealed class ActividadMatrizDto
    {
        public int ActividadID { get; set; }
        public int CategoriaID { get; set; }
        public int ClaseActividadID { get; set; }
        public string DescripcionActividad { get; set; } = "";

        // NUEVO: varias frecuencias por actividad
        public List<int> FrecuenciasIds { get; set; } = new();

        public List<TipoActivoCheckDto> TiposActivos { get; set; } = new();
    }
    public sealed class ActividadMatrizFilaDto
    {
        public int ActividadFrecuenciaID { get; set; }
        public int ActividadID { get; set; }
        public int CategoriaID { get; set; }

        public int ClaseActividadID { get; set; }
        public string ClaseActividadNombre { get; set; } = "";

        public string DescripcionActividad { get; set; } = "";

        public int IdFrecuencia { get; set; }
        public string FrecuenciaNombre { get; set; } = "";

        // Columnas dinámicas (una por TipoActivo)
        public List<TipoActivoCheckDto> TiposActivos { get; set; } = new();
    }

}
