using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion
{
    public class CargaMasivaActividadResponse
    {
        public int ActividadID { get; set; }
        public int? CategoriaID { get; set; }
        public string? NombreCategoria { get; set; }
        public int? IdTipoEquipo { get; set; }
        public string? NombreTipoEquipo { get; set; }
        public int? IdTipoMantenimiento { get; set; }
        public string? NombreTipoMantenimiento { get; set; }
        public int? ClaseActividadID { get; set; }
        public string? NombreClaseActividad { get; set; }

        public string? Descripcion { get; set; }
        public int? UnidadMedidaActividadID { get; set; }
        public string? NombreUnidadMedidaActividad { get; set; }
    }

}
