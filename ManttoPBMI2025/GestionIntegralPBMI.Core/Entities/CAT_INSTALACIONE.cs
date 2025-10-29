using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_INSTALACIONE
{
    public int IdInstalacion { get; set; }

    public string IdInstalacionUT { get; set; } = null!;

    public int? IdActivo { get; set; }

    public string DescripcionInstalacionSAP { get; set; } = null!;

    public string? NombreCortoInstalacion { get; set; }

    public string? Proceso { get; set; }

    public string? TipoInstalacion { get; set; }

    public string? CondicionOperativa { get; set; }

    public string? EntidadFederativa { get; set; }

    public string? Latitud { get; set; }

    public string? Longitud { get; set; }

    public string? QuienAdministra { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public string TipoRegistro { get; set; } = null!;

    public string? DuctoTipo { get; set; }

    public string? Origen { get; set; }

    public string? Destino { get; set; }

    public decimal? LongitudKm { get; set; }

    public string? ManttoIntegralExterno { get; set; }

    public decimal? DiametroPulg { get; set; }

    public decimal? LongitudClase12Km { get; set; }

    public int? Servicio { get; set; }

    public string? ClaveSapDucto { get; set; }

    public string? CondicionFueraOperacion { get; set; }

    public string? PrioridadAtencionTecEcon { get; set; }

    public string? RelevanciaEstrategica { get; set; }

    public virtual ICollection<EQUIPO> EQUIPOs { get; set; } = new List<EQUIPO>();

    public virtual CAT_ACTIVO_PRODUCCION? IdActivoNavigation { get; set; }

    public virtual CatTipoActivoMantenimiento? ServicioNavigation { get; set; }
}
