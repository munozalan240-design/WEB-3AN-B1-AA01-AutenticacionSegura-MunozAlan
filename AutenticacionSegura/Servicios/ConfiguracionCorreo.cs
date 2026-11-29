namespace AutenticacionSegura.Servicios
{
    public class ConfiguracionCorreo
{
    public string Servidor { get; set; } = string.Empty;
    public int Puerto { get; set; }
    public string NombreRemitente { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;     // viene de User Secrets
    public string Contrasena { get; set; } = string.Empty;  // viene de User Secrets
}
}