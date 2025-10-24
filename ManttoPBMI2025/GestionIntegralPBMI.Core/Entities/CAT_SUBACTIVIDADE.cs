using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_SUBACTIVIDADE
{
    public int IdSubactividad { get; set; }

    public string DescripcionSubactividad { get; set; } = null!;

    public int? ActividadId { get; set; }

    public int? TipoMantenimientoId { get; set; }

    public string? Unidad { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual CAT_ACTIVIDADES_PRINCIPALE? Actividad { get; set; }

    public virtual CAT_TIPOS_MANTENIMIENTO? TipoMantenimiento { get; set; }
}
