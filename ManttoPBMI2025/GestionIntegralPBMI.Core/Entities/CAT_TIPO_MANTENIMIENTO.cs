using System;

namespace GestionIntegralPBMI.Core.Entities
{
    public class CAT_TIPO_MANTENIMIENTO
    {
        public int IdTipoMantenimiento { get; set; }
        public string DescripcionTipoMantenimiento { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string UsuarioModificacion { get; set; }
    }
}