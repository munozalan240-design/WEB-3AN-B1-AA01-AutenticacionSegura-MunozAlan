using System.Security.Claims;
using AutenticacionSegura.Datos;
using AutenticacionSegura.Models;
using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Servicios
{
    public class ServicioPerfil : IServicioPerfil
    {
        private readonly UserManager<Usuario> _gestorUsuarios;
        private readonly SignInManager<Usuario> _gestorSesion;

        public ServicioPerfil(UserManager<Usuario> gestorUsuarios, SignInManager<Usuario> gestorSesion)
        {
            _gestorUsuarios = gestorUsuarios;
            _gestorSesion = gestorSesion;
        }

        // Siempre trabaja con el usuario de la sesión: solo puede ver SU propio perfil
        public async Task<PerfilVM?> ObtenerPerfilAsync(ClaimsPrincipal usuarioActual)
        {
            var usuario = await _gestorUsuarios.GetUserAsync(usuarioActual);
            if (usuario == null) return null;

            var roles = await _gestorUsuarios.GetRolesAsync(usuario);

            return new PerfilVM
            {
                NombreCompleto = usuario.NombreCompleto,
                Correo = usuario.Email ?? string.Empty,
                Roles = string.Join(", ", roles),
                FechaRegistro = usuario.FechaRegistro.ToLocalTime()
            };
        }

        public async Task<ResultadoOperacion> CambiarContrasenaAsync(ClaimsPrincipal usuarioActual, CambiarContrasenaVM modelo)
        {
            var usuario = await _gestorUsuarios.GetUserAsync(usuarioActual);
            if (usuario == null) return ResultadoOperacion.Fallo("Usuario no encontrado.");

            // Identity verifica la contraseña actual; si es incorrecta NO cambia nada
            var resultado = await _gestorUsuarios.ChangePasswordAsync(
                usuario, modelo.ContrasenaActual, modelo.NuevaContrasena);

            if (!resultado.Succeeded)
                return ResultadoOperacion.Fallo(resultado.Errors.Select(e => e.Description));

            // Renueva la cookie para que la sesión actual siga válida
            await _gestorSesion.RefreshSignInAsync(usuario);
            return ResultadoOperacion.Ok();
        }
    }
}