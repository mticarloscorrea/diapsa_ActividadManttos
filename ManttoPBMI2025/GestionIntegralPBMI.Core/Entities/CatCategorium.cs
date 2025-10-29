using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CatCategorium
{
    public int CategoriaID { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<Actividad> Actividads { get; set; } = new List<Actividad>();

    public virtual ICollection<CatTipoActivoMantenimiento> CatTipoActivoMantenimientos { get; set; } = new List<CatTipoActivoMantenimiento>();

    public virtual ICollection<EQUIPO> EQUIPOs { get; set; } = new List<EQUIPO>();
}
