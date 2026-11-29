using System.Security.Claims;
using AutenticacionSegura.Models;

namespace AutenticacionSegura.Servicios
{
    public interface IServicioPerfil
    {
        Task<PerfilVM?> ObtenerPerfilAsync(ClaimsPrincipal usuarioActual);
        Task<ResultadoOperacion> CambiarContrasenaAsync(ClaimsPrincipal usuarioActual, CambiarContrasenaVM modelo);
    }
}