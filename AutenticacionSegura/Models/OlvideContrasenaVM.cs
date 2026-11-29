using System.ComponentModel.DataAnnotations;

namespace AutenticacionSegura.Models
{
    public class OlvideContrasenaVM
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Correo no válido.")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;
    }
}