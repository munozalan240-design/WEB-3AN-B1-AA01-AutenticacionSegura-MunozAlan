using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Datos
{
    public class Usuario : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }
}