using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class V_FORMATO_PBI_COMPLETO
{
    public int IdFormatoPBI { get; set; }

    public string? ActivoProduccion { get; set; }

    public string? ActivoProduccionDescripcion { get; set; }

    public string? Subdireccion { get; set; }

    public string? ClavePrograma { get; set; }

    public string? DescripcionPrograma { get; set; }

    public string? ClaveTipoObjeto { get; set; }

    public string? DescripcionTipoObjeto { get; set; }

    public string? NumeroContrato { get; set; }

    public string? DescripcionContrato { get; set; }

    public string? IdInstalacionUT { get; set; }

    public string? DescripcionInstalacionSAP { get; set; }

    public string? NumeroSAPEquipo { get; set; }

    public string? DescripcionEquipo { get; set; }

    public string? TagEquipo { get; set; }

    public string? CondicionOperativa { get; set; }

    public string? NumeroPlanSAP { get; set; }

    public string? IdAnomalia { get; set; }

    public string? IdHIM { get; set; }

    public string? DescripcionTipoMantenimiento { get; set; }

    public string? DescripcionEspecialidad { get; set; }

    public string? DescripcionActividadPrincipal { get; set; }

    public string? DescripcionSubactividad { get; set; }

    public string? DescripcionFrecuencia { get; set; }

    public string? DescripcionFaseObra { get; set; }

    public string? DescripcionTipoObra { get; set; }

    public string? DescripcionInstalacionK { get; set; }

    public string? DescripcionActividadGAE { get; set; }

    public string? DescripcionResponsableActividad { get; set; }

    public string? DescripcionResponsableContrato { get; set; }

    public string? DescripcionIntervencionPozo { get; set; }

    public decimal? CostoUnitarioActividad { get; set; }

    public int? CantidadMantto { get; set; }

    public decimal? CostoTotalTarea { get; set; }

    public decimal? CostoTotalAnual { get; set; }

    public string? Estatus { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }
}
