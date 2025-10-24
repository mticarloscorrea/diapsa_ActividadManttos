using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_ACTIVIDADES_PRINCIPALE
{
    public int IdActividadPrincipal { get; set; }

    public string DescripcionActividadPrincipal { get; set; } = null!;

    public int? TipoMantenimientoId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<CAT_SUBACTIVIDADE> CAT_SUBACTIVIDADEs { get; set; } = new List<CAT_SUBACTIVIDADE>();
}
