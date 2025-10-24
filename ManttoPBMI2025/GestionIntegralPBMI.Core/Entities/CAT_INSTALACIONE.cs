using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_INSTALACIONE
{
    public int IdInstalacion { get; set; }

    public string IdInstalacionUT { get; set; } = null!;

    public int IdActivo { get; set; }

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

    public int? idInstalacionEquipo { get; set; }

    public string? Municipio { get; set; }

    public string? ClaseDucto { get; set; }

    public string? DucDDV { get; set; }

    public int? IdSubdireccion { get; set; }

    public string? Origen { get; set; }

    public string? Destino { get; set; }

    public double? LongitudKM { get; set; }

    public string? TipoZonaDucto { get; set; }

    public string? NombreInstalacionDucto { get; set; }

    public double? DiametroNominalPulgadas { get; set; }

    public double? LongitudClaseMK { get; set; }

    public string? TipoServicioDucto { get; set; }

    public string? EspecificacionTuberia { get; set; }

    public string? TipoDucto { get; set; }

    public string? ClaveSAPDucto { get; set; }

    public string? Prioridad { get; set; }

    public string? Relevancia { get; set; }

    public int? IdMunicipio { get; set; }

    public int? IdEntidadFederativa { get; set; }

    public virtual ICollection<EQUIPO> EQUIPOs { get; set; } = new List<EQUIPO>();

    public virtual CAT_ACTIVO_PRODUCCION IdActivoNavigation { get; set; } = null!;
}
