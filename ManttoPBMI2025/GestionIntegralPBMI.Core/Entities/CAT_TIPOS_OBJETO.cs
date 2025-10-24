using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_TIPOS_OBJETO
{
    public int IdTipoObjeto { get; set; }

    public string ClaveTipoObjeto { get; set; } = null!;

    public string DescripcionTipoObjeto { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }
}
