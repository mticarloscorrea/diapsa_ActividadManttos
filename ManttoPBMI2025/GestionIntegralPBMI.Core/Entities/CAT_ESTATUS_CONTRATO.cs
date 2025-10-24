using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_ESTATUS_CONTRATO
{
    public int IdEstatusContrato { get; set; }

    public string? EstatusContrato { get; set; }

    public virtual ICollection<CAT_CONTRATO> CAT_CONTRATOs { get; set; } = new List<CAT_CONTRATO>();
}
