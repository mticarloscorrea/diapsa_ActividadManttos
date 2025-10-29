using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class EQUIPO
{
    public int IdEquipo { get; set; }

    public string NumeroSAPEquipo { get; set; } = null!;

    public string DescripcionEquipo { get; set; } = null!;

    public string? TagEquipo { get; set; }

    public string? CondicionOperativa { get; set; }

    public int? IdInstalacion { get; set; }

    public int? IdTipoEquipo { get; set; }

    public int IdActivoProduccion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public int? NivelesId { get; set; }

    public string? TipoEquipoNombre { get; set; }

    public string? StatusSistema { get; set; }

    public int? AgrupadorDenominacion { get; set; }

    public string? Fabricante { get; set; }

    public string? NumeroSerie { get; set; }

    public string? DenominacionTipo { get; set; }

    public string? NumeroIdentificacionTecnica { get; set; }

    public string? Emplazamiento { get; set; }

    public string? IndicadorABC { get; set; }

    public string? CentroCosto { get; set; }

    public string? CentroPlanificacion { get; set; }

    public string? PerfilCatalogo { get; set; }

    public string? ClaseEquipo { get; set; }

    public string? EquipoSuperior { get; set; }

    public string? UbicacionTecnicaSistema { get; set; }

    public string? DenominacionSistema { get; set; }

    public string? CampoClasif { get; set; }

    public string? ActivoFijo { get; set; }

    public virtual CatTipoActivoMantenimiento? AgrupadorDenominacionNavigation { get; set; }

    public virtual CAT_ACTIVO_PRODUCCION IdActivoProduccionNavigation { get; set; } = null!;

    public virtual CAT_INSTALACIONE? IdInstalacionNavigation { get; set; }

    public virtual CatCategorium? IdTipoEquipoNavigation { get; set; }

    public virtual NivelesEquipo? Niveles { get; set; }
}
