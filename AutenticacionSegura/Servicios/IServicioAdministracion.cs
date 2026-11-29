using AutenticacionSegura.Models;

namespace AutenticacionSegura.Servicios
{
    public interface IServicioAdministracion
    {
        Task<List<UsuarioAdminVM>> ListarUsuariosAsync();
        Task<ResultadoOperacion> CambiarRolAsync(string usuarioId, string nuevoRol);
        Task<ResultadoOperacion> CambiarEstadoAsync(string usuarioId, bool activo, string? adminActualId);
    }
}