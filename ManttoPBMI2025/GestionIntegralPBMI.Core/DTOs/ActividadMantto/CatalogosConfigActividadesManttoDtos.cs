using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.ActividadMantto
{
    public class CategoriaDto
    {
        public int CategoriaID { get; set; }
        public string Nombre { get; set; } = "";
    }

    public class ClaseActividadDto
    {
        public int ClaseActividadID { get; set; }
        public string Nombre { get; set; } = "";
    }

    public class UnidadActividadDto
    {
        public int UnidadMedidaActividadID { get; set; }
        public string Nombre { get; set; } = "";
    }

    public class TipoActivoMantenimientoDto
    {
        public int TipoActivoID { get; set; }
        public string Nombre { get; set; } = "";
        public int CategoriaID { get; set; }
        public string? Categoria { get; set; }
    }

    public class TipoEquipoDto
    {
        public int IdTipoEquipo { get; set; }
        public string DescripcionTipoEquipo { get; set; } = "";
        public string? CodigoTipoEquipo { get; set; }
    }

    public class TipoMantenimientoDto
    {
        public int IdTipoMantenimiento { get; set; }
        public string DescripcionTipoMantenimiento { get; set; } = "";
    }

    public class FrecuenciaDto
    {
        public int IdFrecuencia { get; set; }
        public string? Frecuencia { get; set; }
        public decimal? FrecuenciaDecimal { get; set; }
        public string? FrecuenciaDescGAM { get; set; }
        public string? TipoFrecuencia { get; set; }
        public int? Prioridad { get; set; }
    }
}
