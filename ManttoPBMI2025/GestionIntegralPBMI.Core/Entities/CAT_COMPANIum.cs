using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_COMPANIum
{
    public int IdCompania { get; set; }

    public string? Compania { get; set; }

    public virtual ICollection<CAT_CONTRATO> CAT_CONTRATOs { get; set; } = new List<CAT_CONTRATO>();
}
