using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_INTERVENCION_POZO
{
    public int IdIntervencionPozo { get; set; }

    public string DescripcionIntervencionPozo { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }
}
