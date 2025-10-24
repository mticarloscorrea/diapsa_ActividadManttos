using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_FORMATO_PBI
{
    public int IdFormatoPBI { get; set; }

    public string? ActivoProduccion { get; set; }

    public int? IdActivoProduccion { get; set; }

    public int? IdSubdireccion { get; set; }

    public int? IdPrograma { get; set; }

    public int? IdTipoObjeto { get; set; }

    public int? IdContrato { get; set; }

    public int? IdInstalacion { get; set; }

    public int? IdEquipo { get; set; }

    public int? IdPlanSAP { get; set; }

    public int? IdTipoMantenimiento { get; set; }

    public int? IdEspecialidad { get; set; }

    public int? IdActividadPrincipal { get; set; }

    public int? IdSubactividad { get; set; }

    public int? IdFrecuencia { get; set; }

    public int? IdFaseObra { get; set; }

    public int? IdTipoObra { get; set; }

    public int? IdInstalacionK { get; set; }

    public int? IdActividadGAE { get; set; }

    public int? IdResponsableActividad { get; set; }

    public int? IdResponsableContrato { get; set; }

    public int? IdIntervencionPozo { get; set; }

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
