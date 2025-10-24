using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_MUNICIPIO
{
    public int IdMunicipio { get; set; }

    public int IdEntidad { get; set; }

    public string NombreMunicipio { get; set; } = null!;

    public string CabeceraMunicipal { get; set; } = null!;

    public string CodigoINEGI { get; set; } = null!;

    public int IdEstatus { get; set; }
}
