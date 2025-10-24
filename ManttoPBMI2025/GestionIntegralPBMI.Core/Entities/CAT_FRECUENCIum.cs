using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_FRECUENCIum
{
    public int IdFrecuencia { get; set; }

    public string? Frecuencia { get; set; }

    public decimal? FrecuenciaDecimal { get; set; }

    public string? FrecuenciaDescGAM { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public string? TipoFrecuencia { get; set; }

    public int? Prioridad { get; set; }

    public virtual ICollection<ActividadFrecuencium> ActividadFrecuencia { get; set; } = new List<ActividadFrecuencium>();
}
