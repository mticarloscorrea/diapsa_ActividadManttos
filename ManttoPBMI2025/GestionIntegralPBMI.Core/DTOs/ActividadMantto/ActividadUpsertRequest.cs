using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.ActividadMantto
{

    public sealed class ActividadUpsertRequest
    {
        public int? ActividadID { get; set; }
        public int CategoriaID { get; set; }
        public int ClaseActividadID { get; set; }
        public string Descripcion { get; set; } = "";

        // NUEVO: múltiples frecuencias seleccionadas en la UI
        public List<int> FrecuenciasIds { get; set; } = new();
        public int? IdTipoMantenimiento { get; set; }              // <- nuevo
        public int? UnidadMedidaActividadID { get; set; }           // <- nuevo

        // Mantén tu estructura actual
        public List<TipoActivoCheckItem> TiposActivos { get; set; } = new();
    }
    public sealed class TipoActivoCheckItem
    {
        public int TipoActivoID { get; set; }
        public bool Aplica { get; set; }
    }
}
