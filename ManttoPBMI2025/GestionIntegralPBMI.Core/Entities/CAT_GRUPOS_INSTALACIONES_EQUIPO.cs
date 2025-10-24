using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_GRUPOS_INSTALACIONES_EQUIPO
{
    public int idGrupoInstalacionEquipo { get; set; }

    public string descripcionGrupoInstalacionEquipo { get; set; } = null!;

    public string? codigoGrupoInstalacionEquipo { get; set; }
}
