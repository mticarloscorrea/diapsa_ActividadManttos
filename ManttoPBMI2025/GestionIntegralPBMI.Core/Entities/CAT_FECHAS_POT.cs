using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_FECHAS_POT
{
    /// <summary>
    /// Fecha considerada como inicio del perido correspondiente 
    /// </summary>
    public string FechaInicioPots { get; set; } = null!;

    /// <summary>
    /// Fecha considerada como Final del perido correspondiente 
    /// </summary>
    public string? FechaFinalPots { get; set; }

    /// <summary>
    /// Fecha considerada como ultima para el cierre del periodo correspondiente 
    /// </summary>
    public string? FechaCierrePots { get; set; }

    /// <summary>
    /// Numero de Pots Correspondiente al perido
    /// </summary>
    public string? NumPots { get; set; }

    /// <summary>
    /// Determina si el registro es para validar las pantalla de autorizar actividades o para registrar avances
    /// </summary>
    public string? tipo_asignacion { get; set; }

    public string? years { get; set; }

    public long ID_CAT_FECHAS_POTS { get; set; }
}
