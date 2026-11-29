namespace AutenticacionSegura.Models
{
    public class PerfilVM
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }
}