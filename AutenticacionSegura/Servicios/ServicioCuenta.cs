using System.Net;
using System.Text;
using AutenticacionSegura.Datos;
using AutenticacionSegura.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace AutenticacionSegura.Servicios
{
    public class ServicioCuenta : IServicioCuenta
    {
        private const string MensajeEnlaceInvalido = "El enlace no es válido, ya venció o ya fue utilizado.";

        private readonly UserManager<Usuario> _gestorUsuarios;
        private readonly SignInManager<Usuario> _gestorSesion;
        private readonly IServicioCorreo _servicioCorreo;

        public ServicioCuenta(UserManager<Usuario> gestorUsuarios,
                              SignInManager<Usuario> gestorSesion,
                              IServicioCorreo servicioCorreo)
        {
            _gestorUsuarios = gestorUsuarios;
            _gestorSesion = gestorSesion;
            _servicioCorreo = servicioCorreo;
        }

        // ===== REGISTRO =====
        public async Task<ResultadoOperacion> RegistrarAsync(RegistroVM modelo)
        {
            var correo = modelo.Correo.Trim();

            var usuario = new Usuario
            {
                UserName = correo,
                Email = correo,
                NombreCompleto = modelo.NombreCompleto.Trim(),
                Activo = true
            };

            var resultado = await _gestorUsuarios.CreateAsync(usuario, modelo.Contrasena);
            if (!resultado.Succeeded)
                return ResultadoOperacion.Fallo(resultado.Errors.Select(e => e.Description));

            // Regla: TODO usuario nuevo es Cliente
            await _gestorUsuarios.AddToRoleAsync(usuario, InicializadorBD.RolCliente);
            return ResultadoOperacion.Ok();
        }

        // ===== LOGIN =====
        public async Task<ResultadoLogin> IniciarSesionAsync(IniciarSesionVM modelo)
        {
            var usuario = await _gestorUsuarios.FindByEmailAsync(modelo.Correo.Trim());
            if (usuario == null || !usuario.Activo)
                return ResultadoLogin.Fallido;

            var resultado = await _gestorSesion.PasswordSignInAsync(
                usuario, modelo.Contrasena, modelo.Recordarme, lockoutOnFailure: true);

            if (resultado.Succeeded) return ResultadoLogin.Exito;
            if (resultado.IsLockedOut) return ResultadoLogin.Bloqueado;
            return ResultadoLogin.Fallido;
        }

        public Task CerrarSesionAsync() => _gestorSesion.SignOutAsync();

        // ===== OLVIDÉ MI CONTRASEÑA =====
        public async Task SolicitarRecuperacionAsync(string correo, Func<string, string, string> crearEnlace)
        {
            var usuario = await _gestorUsuarios.FindByEmailAsync(correo.Trim());

            // No revelamos si el correo existe: simplemente no enviamos nada
            if (usuario == null || !usuario.Activo) return;

            // Identity genera un token con vencimiento (30 min, configurado en Program.cs)
            var token = await _gestorUsuarios.GeneratePasswordResetTokenAsync(usuario);
            var tokenCodificado = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var enlace = crearEnlace(usuario.Id, tokenCodificado);

            var cuerpo = $@"
                <h2>Recuperación de contraseña</h2>
                <p>Hola {WebUtility.HtmlEncode(usuario.NombreCompleto)},</p>
                <p>Recibimos una solicitud para restablecer tu contraseña en el sistema del Taller Automotriz.</p>
                <p><a href=""{enlace}"">Haz clic aquí para crear una nueva contraseña</a></p>
                <p>Este enlace vence en <strong>30 minutos</strong> y solo puede usarse <strong>una vez</strong>.</p>
                <p>Si no solicitaste este cambio, ignora este mensaje.</p>";

            await _servicioCorreo.EnviarAsync(usuario.Email!, "Recuperación de contraseña - Taller Automotriz", cuerpo);
        }

        // ===== RESTABLECER CONTRASEÑA =====
        public async Task<ResultadoOperacion> RestablecerContrasenaAsync(RestablecerContrasenaVM modelo)
        {
            var usuario = await _gestorUsuarios.FindByIdAsync(modelo.UsuarioId);
            if (usuario == null) return ResultadoOperacion.Fallo(MensajeEnlaceInvalido);

            string token;
            try
            {
                token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(modelo.Token));
            }
            catch
            {
                return ResultadoOperacion.Fallo(MensajeEnlaceInvalido);
            }

            // Si el token es inválido, venció o ya se usó, Identity lo rechaza.
            // Al usarlo bien, cambia el SecurityStamp y el token queda invalidado.
            var resultado = await _gestorUsuarios.ResetPasswordAsync(usuario, token, modelo.NuevaContrasena);
            if (!resultado.Succeeded)
                return ResultadoOperacion.Fallo(resultado.Errors.Select(e => e.Description));

            // Desbloquear la cuenta si estaba bloqueada
            await _gestorUsuarios.SetLockoutEndDateAsync(usuario, null);
            await _gestorUsuarios.ResetAccessFailedCountAsync(usuario);

            return ResultadoOperacion.Ok();
        }
    }
}