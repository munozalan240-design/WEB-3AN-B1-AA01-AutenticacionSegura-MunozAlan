using System.Security.Claims;
using AutenticacionSegura.Datos;
using AutenticacionSegura.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSegura.Controllers
{
    // Protegido en el SERVIDOR: solo el rol Administrador entra.
    // Un Cliente es enviado a "Acceso denegado" aunque escriba la URL.
    [Authorize(Roles = InicializadorBD.RolAdministrador)]
    public class AdministracionController : Controller
    {
        private readonly IServicioAdministracion _servicioAdmin;

        public AdministracionController(IServicioAdministracion servicioAdmin)
        {
            _servicioAdmin = servicioAdmin;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarios = await _servicioAdmin.ListarUsuariosAsync();
            return View(usuarios);
        }

        [HttpPost]
        public async Task<IActionResult> CambiarRol(string id, string rol)
        {
            var resultado = await _servicioAdmin.CambiarRolAsync(id, rol);
            MostrarResultado(resultado, "Rol actualizado correctamente.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> CambiarEstado(string id, bool activo)
        {
            var adminActualId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var resultado = await _servicioAdmin.CambiarEstadoAsync(id, activo, adminActualId);
            MostrarResultado(resultado, activo ? "Cuenta habilitada." : "Cuenta deshabilitada.");
            return RedirectToAction(nameof(Index));
        }

        private void MostrarResultado(ResultadoOperacion resultado, string mensajeExito)
        {
            if (resultado.Exito) TempData["Mensaje"] = mensajeExito;
            else TempData["Error"] = string.Join(" ", resultado.Errores);
        }
    }
}