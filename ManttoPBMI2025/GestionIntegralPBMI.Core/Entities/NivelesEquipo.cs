using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class NivelesEquipo
{
    public int IdNiveles { get; set; }

    public string? Niveles { get; set; }

    public virtual ICollection<EQUIPO> EQUIPOs { get; set; } = new List<EQUIPO>();
}
