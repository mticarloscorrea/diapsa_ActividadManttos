using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_TipoCalculo
{
    public int TipoCalculoId { get; set; }

    public string TipoCalculoCodigo { get; set; } = null!;

    public string TipoCalculoNombre { get; set; } = null!;
}
