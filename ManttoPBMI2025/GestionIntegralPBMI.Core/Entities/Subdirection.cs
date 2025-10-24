using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIntegralPBMI.Core.Entities
{
    [Table("CAT_SUBDIRECCION")]
    public class Subdirection
    {
        [Key]
        public int IdSubdireccion { get; set; }
        public string DescripcionSubdireccion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }
    }
}