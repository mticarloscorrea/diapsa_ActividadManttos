using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public int? IdPersona { get; set; }

    public string? AspNetUserId { get; set; }

    public string? Nombre { get; set; }

    public string? PemexId { get; set; }

    public int? Cve_Subdireccion { get; set; }

    public int? Cve_Centro_Gestor { get; set; }

    public string? Cve_Depto { get; set; }

    public string? Email { get; set; }

    public string? Estatus { get; set; }

    public bool Activo { get; set; }

    public DateTime? FechaUltimoAcceso { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public string? UsuarioCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual AspNetUser? AspNetUser { get; set; }

    public virtual Persona? IdPersonaNavigation { get; set; }

    public virtual ICollection<RolUsuario> RolUsuarios { get; set; } = new List<RolUsuario>();
}
