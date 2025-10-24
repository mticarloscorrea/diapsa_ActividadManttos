using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_RESIDENCIA_ADMINISTRATIVA
{
    public int IdResidencia { get; set; }

    public string? ResidenciaAdministrativa { get; set; }

    public virtual ICollection<CAT_CONTRATO> CAT_CONTRATOs { get; set; } = new List<CAT_CONTRATO>();
}
