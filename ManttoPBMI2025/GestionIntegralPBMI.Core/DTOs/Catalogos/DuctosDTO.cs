using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos
{

    public class DuctosDTO
    {
        public List<CatalogoDuctoDto> Activos { get; set; } = new();
        public List<CatalogoDuctoDto> Subdirecciones { get; set; } = new();
        public List<CatalogoDuctoDto> Entidades { get; set; } = new();
        public List<string> Clases { get; set; } = new();
        public List<string> DuctoDDVs { get; set; } = new();
        public List<string> TipoZonas { get; set; } = new();
        public List<string> TipoDuctos { get; set; } = new();
        public List<string> TipoServicios { get; set; } = new();
        public List<string> Prioridades { get; set; } = new();
        public List<string> Relevancias { get; set; } = new();
        public List<string> Condiciones { get; set; } = new();
    }

    public class CatalogoDuctoDto
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
    }
}
