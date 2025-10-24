using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class ACTIVIDADES_MANTTO
{
    public long ID_ACTIVIDAD { get; set; }

    public int IdActivoProduccion { get; set; }

    public int idTipoCalculo { get; set; }

    public int? IdInstalacion { get; set; }

    public int? IdContrato { get; set; }

    public int? IdTipoEquipo { get; set; }

    public int? IdEquipo { get; set; }

    public int? IdTipoMantenimiento { get; set; }

    public int? IdPrograma { get; set; }

    public int? IdTipoObjeto { get; set; }

    public int? IdSubactividad { get; set; }

    public int? IdActividadPrincipal { get; set; }

    public int? IdFrecuencia { get; set; }

    public string? ANIO { get; set; }

    public string? UNIDADES { get; set; }

    public decimal? PRECIO_UNIT_ADM { get; set; }

    public decimal? PRECIO_UNIT_TER { get; set; }

    public decimal? PRECIO_CONTRATO { get; set; }

    public string? FRECUENCIA { get; set; }

    public DateOnly? FECHA_INICIO { get; set; }

    public int? NO_VECES { get; set; }

    public string? NumeroSAP { get; set; }

    public string? DescripcionComponente { get; set; }

    public DateOnly? FechaCorregido { get; set; }

    public virtual ICollection<ACTIVIDADES_DETALLE> ACTIVIDADES_DETALLEs { get; set; } = new List<ACTIVIDADES_DETALLE>();
}
