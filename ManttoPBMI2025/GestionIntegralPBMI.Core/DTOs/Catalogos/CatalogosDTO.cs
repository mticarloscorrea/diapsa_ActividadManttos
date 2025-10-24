using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos
{

    public class InstalacionCatalogosDto
    {
        public List<CatalogoDto> Activos { get; set; } = new();
        public List<CatalogoDto> Subdirecciones { get; set; } = new();

        public List<string> Procesos { get; set; } = new();
        public List<string> TiposInstalacion { get; set; } = new();
        public List<string> Condiciones { get; set; } = new();
        public List<string> Entidades { get; set; } = new();
    }

    public class CatalogoDto
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
    }
}
