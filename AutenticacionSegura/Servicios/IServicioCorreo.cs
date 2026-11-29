namespace AutenticacionSegura.Servicios
{
    // Interfaz de correo (equivale al IEmailService que pide el deber)
    public interface IServicioCorreo
    {
        Task EnviarAsync(string destinatario, string asunto, string cuerpoHtml);
    }
}