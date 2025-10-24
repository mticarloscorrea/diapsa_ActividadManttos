using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CatTipoActivoMantenimiento
{
    public int TipoActivoID { get; set; }

    public string Nombre { get; set; } = null!;

    public int CategoriaID { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual ICollection<ActividadAplicacion> ActividadAplicacions { get; set; } = new List<ActividadAplicacion>();

    public virtual CatCategorium Categoria { get; set; } = null!;
}
