using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion
{
    public class CatDuctoResponse
    {
        public int IdDucto { get; set; }
        public string IdInstalacionUT { get; set; } = string.Empty;
        public string DescripcionInstalacionSAP { get; set; } = string.Empty;
        public int IdSubdireccion { get; set; }
        public int IdActivo { get; set; }
        public string? NombreActivo { get; set; }
        public string? ClaveSAP { get; set; }
        public string? Clase { get; set; }
        public string? DuctoDDV { get; set; }
        public int IdEntidadFederativa { get; set; }
        public int IdMunicipioEntidad { get; set; }
        public string? Origen { get; set; }
        public string? Destino { get; set; }
        public string? NombreInstalacionDucto { get; set; }
        public string? TipoZona { get; set; }
        public string? LongitudKM { get; set; }
        public string? Diametro { get; set; }
        public string? LongitudClase { get; set; }
        public string? EspecificacionTuberia { get; set; }
        public string? TipoServicio { get; set; }
        public string? TipoDucto { get; set; }
        public string? Prioridad { get; set; }
        public string? Relevancia { get; set; }
        public string? CondicionOperativa { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public int IdGrupoInstalacion { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

}
