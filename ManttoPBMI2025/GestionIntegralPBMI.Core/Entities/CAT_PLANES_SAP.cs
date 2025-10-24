using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_PLANES_SAP
{
    public int IdPlanSAP { get; set; }

    public string? NumeroPlanSAP { get; set; }

    public string? IdAnomalia { get; set; }

    public string? IdHIM { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }
}
