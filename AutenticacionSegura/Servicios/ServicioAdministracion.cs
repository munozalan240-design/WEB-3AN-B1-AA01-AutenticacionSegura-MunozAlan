using AutenticacionSegura.Datos;
using AutenticacionSegura.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSegura.Servicios
{
    public class ServicioAdministracion : IServicioAdministracion
    {
        private readonly UserManager<Usuario> _gestorUsuarios;

        public ServicioAdministracion(UserManager<Usuario> gestorUsuarios)
        {
            _gestorUsuarios = gestorUsuarios;
        }

        // ===== LISTAR USUARIOS =====
        public async Task<List<UsuarioAdminVM>> ListarUsuariosAsync()
        {
            var usuarios = await _gestorUsuarios.Users
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();

            var lista = new List<UsuarioAdminVM>();
            foreach (var u in usuarios)
            {
                var roles = await _gestorUsuarios.GetRolesAsync(u);
                lista.Add(new UsuarioAdminVM
                {
                    Id = u.Id,
                    NombreCompleto = u.NombreCompleto,
                    Correo = u.Email ?? string.Empty,
                    Rol = roles.FirstOrDefault() ?? "(sin rol)",
                    Activo = u.Activo,
                    Bloqueado = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow
                });
            }
            return lista;
        }

        // ===== CAMBIAR ROL =====
        public async Task<ResultadoOperacion> CambiarRolAsync(string usuarioId, string nuevoRol)
        {
            // Solo se aceptan los 2 roles del sistema
            if (nuevoRol != InicializadorBD.RolAdministrador && nuevoRol != InicializadorBD.RolCliente)
                return ResultadoOperacion.Fallo("Rol no válido.");

            var usuario = await _gestorUsuarios.FindByIdAsync(usuarioId);
            if (usuario == null) return ResultadoOperacion.Fallo("Usuario no encontrado.");

            var rolesActuales = await _gestorUsuarios.GetRolesAsync(usuario);
            if (rolesActuales.Count == 1 && rolesActuales.Contains(nuevoRol))
                return ResultadoOperacion.Fallo("El usuario ya tiene ese rol.");

            // Regla: no quitar privilegios al último administrador activo
            if (rolesActuales.Contains(InicializadorBD.RolAdministrador) &&
                nuevoRol != InicializadorBD.RolAdministrador &&
                await EsUltimoAdminActivoAsync(usuario))
                return ResultadoOperacion.Fallo("No se puede quitar el rol al último administrador activo.");

            var quitar = await _gestorUsuarios.RemoveFromRolesAsync(usuario, rolesActuales);
            if (!quitar.Succeeded) return ResultadoOperacion.Fallo(quitar.Errors.Select(e => e.Description));

            var agregar = await _gestorUsuarios.AddToRoleAsync(usuario, nuevoRol);
            if (!agregar.Succeeded) return ResultadoOperacion.Fallo(agregar.Errors.Select(e => e.Description));

            // Invalida su cookie: en máx. 1 minuto debe volver a iniciar sesión con el nuevo rol
            await _gestorUsuarios.UpdateSecurityStampAsync(usuario);
            return ResultadoOperacion.Ok();
        }

        // ===== HABILITAR / DESHABILITAR =====
        public async Task<ResultadoOperacion> CambiarEstadoAsync(string usuarioId, bool activo, string? adminActualId)
        {
            var usuario = await _gestorUsuarios.FindByIdAsync(usuarioId);
            if (usuario == null) return ResultadoOperacion.Fallo("Usuario no encontrado.");

            if (!activo)
            {
                if (usuario.Id == adminActualId)
                    return ResultadoOperacion.Fallo("No puedes deshabilitar tu propia cuenta.");

                if (await _gestorUsuarios.IsInRoleAsync(usuario, InicializadorBD.RolAdministrador) &&
                    await EsUltimoAdminActivoAsync(usuario))
                    return ResultadoOperacion.Fallo("No se puede deshabilitar al último administrador activo.");
            }

            usuario.Activo = activo;
            var resultado = await _gestorUsuarios.UpdateAsync(usuario);
            if (!resultado.Succeeded) return ResultadoOperacion.Fallo(resultado.Errors.Select(e => e.Description));

            // Si se deshabilita, se cierra su sesión (máx. 1 minuto)
            if (!activo)
                await _gestorUsuarios.UpdateSecurityStampAsync(usuario);

            return ResultadoOperacion.Ok();
        }

        // ¿Este usuario es el único administrador activo?
        private async Task<bool> EsUltimoAdminActivoAsync(Usuario usuario)
        {
            var admins = await _gestorUsuarios.GetUsersInRoleAsync(InicializadorBD.RolAdministrador);
            var activos = admins.Where(a => a.Activo).ToList();
            return activos.Count <= 1 && activos.Any(a => a.Id == usuario.Id);
        }
    }
}