using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_ESPECIALIDAD
{
    public int IdEspecialidad { get; set; }

    public string? Especialidad { get; set; }

    public virtual ICollection<CAT_CONTRATO> CAT_CONTRATOs { get; set; } = new List<CAT_CONTRATO>();
}
