using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace AutenticacionSegura.Servicios
{
    public class ServicioCorreoSmtp : IServicioCorreo
    {
        private readonly ConfiguracionCorreo _config;

        public ServicioCorreoSmtp(IOptions<ConfiguracionCorreo> opciones)
        {
            _config = opciones.Value;
        }

        public async Task EnviarAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            using var mensaje = new MailMessage
            {
                From = new MailAddress(_config.Usuario, _config.NombreRemitente),
                Subject = asunto,
                Body = cuerpoHtml,
                IsBodyHtml = true
            };
            mensaje.To.Add(destinatario);

            using var cliente = new SmtpClient(_config.Servidor, _config.Puerto)
            {
                EnableSsl = true,   // conexión cifrada con Gmail
                Credentials = new NetworkCredential(_config.Usuario, _config.Contrasena)
            };

            await cliente.SendMailAsync(mensaje);
        }
    }
}