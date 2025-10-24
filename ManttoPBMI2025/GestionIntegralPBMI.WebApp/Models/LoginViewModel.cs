using System.ComponentModel.DataAnnotations;

namespace GestionIntegralPBMI.WebApp.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; } = string.Empty;
    }
}