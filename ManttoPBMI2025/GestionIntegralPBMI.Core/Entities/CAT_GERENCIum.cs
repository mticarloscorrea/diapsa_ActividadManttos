using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_GERENCIum
{
    public int IdGerencia { get; set; }

    public string? Gerencia { get; set; }

    public virtual ICollection<CAT_CONTRATO> CAT_CONTRATOs { get; set; } = new List<CAT_CONTRATO>();
}
