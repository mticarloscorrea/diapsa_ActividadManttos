using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_MATRIZ_GENERAL
{
    public int idMatrizGeneral { get; set; }

    public string prog { get; set; } = null!;

    public string tipoObjeto { get; set; } = null!;

    public string claseActSAP { get; set; } = null!;

    public string claseOrdenPEF { get; set; } = null!;

    public int idTipoMantenimiento { get; set; }

    public virtual CAT_TIPOS_MANTENIMIENTO idTipoMantenimientoNavigation { get; set; } = null!;
}
