using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class EQUIPO
{
    public int IdEquipo { get; set; }

    public string NumeroSAPEquipo { get; set; } = null!;

    public string DescripcionEquipo { get; set; } = null!;

    public string? TagEquipo { get; set; }

    public string? CondicionOperativa { get; set; }

    public int IdInstalacion { get; set; }

    public int IdTipoEquipo { get; set; }

    public int IdActivoProduccion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public int? idInstalacionEquipo { get; set; }

    public virtual CAT_ACTIVO_PRODUCCION IdActivoProduccionNavigation { get; set; } = null!;

    public virtual CAT_INSTALACIONE IdInstalacionNavigation { get; set; } = null!;

    public virtual CAT_TIPOS_EQUIPO IdTipoEquipoNavigation { get; set; } = null!;
}
