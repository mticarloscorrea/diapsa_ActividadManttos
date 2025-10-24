using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class Actividad
{
    public int ActividadID { get; set; }

    public int CategoriaID { get; set; }

    public int? IdTipoEquipo { get; set; }

    public int? IdTipoMantenimiento { get; set; }

    public int? ClaseActividadID { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? UnidadMedidaActividadID { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<ActividadFrecuencium> ActividadFrecuencia { get; set; } = new List<ActividadFrecuencium>();

    public virtual CatCategorium Categoria { get; set; } = null!;

    public virtual CatClaseActividad? ClaseActividad { get; set; }

    public virtual CAT_TIPOS_EQUIPO? IdTipoEquipoNavigation { get; set; }

    public virtual CAT_TIPOS_MANTENIMIENTO? IdTipoMantenimientoNavigation { get; set; }

    public virtual CatUnidadMedidaActividad? UnidadMedidaActividad { get; set; }
}
