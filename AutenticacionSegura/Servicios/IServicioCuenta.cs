using AutenticacionSegura.Models;

namespace AutenticacionSegura.Servicios
{
    public interface IServicioCuenta
    {
        Task<ResultadoOperacion> RegistrarAsync(RegistroVM modelo);
        Task<ResultadoLogin> IniciarSesionAsync(IniciarSesionVM modelo);
        Task CerrarSesionAsync();

        // Recuperación de contraseña
        Task SolicitarRecuperacionAsync(string correo, Func<string, string, string> crearEnlace);
        Task<ResultadoOperacion> RestablecerContrasenaAsync(RestablecerContrasenaVM modelo);
    }
}