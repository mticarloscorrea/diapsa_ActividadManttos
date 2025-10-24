using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class Autorizacion
{
    public long IdAutorizacion { get; set; }

    public long? IdActividad { get; set; }

    public string? Anio { get; set; }

    public int? Pot { get; set; }

    public double? Costo { get; set; }
}
