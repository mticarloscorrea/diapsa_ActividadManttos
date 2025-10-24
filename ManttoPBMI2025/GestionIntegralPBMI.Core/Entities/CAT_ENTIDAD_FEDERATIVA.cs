using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_ENTIDAD_FEDERATIVA
{
    public int IdEntidad { get; set; }

    public string NombreEntidad { get; set; } = null!;

    public string NombreCapital { get; set; } = null!;

    public string AbreviaturaISO { get; set; } = null!;

    public int IdEstatus { get; set; }
}
