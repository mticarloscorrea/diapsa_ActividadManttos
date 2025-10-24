using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_SUBDIRECCION
{
    public int IdSubdireccion { get; set; }

    public string DescripcionSubdireccion { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<CAT_ACTIVO_PRODUCCION> CAT_ACTIVO_PRODUCCIONs { get; set; } = new List<CAT_ACTIVO_PRODUCCION>();
}
