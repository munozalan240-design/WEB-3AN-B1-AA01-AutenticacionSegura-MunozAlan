using AutenticacionSegura.Models;
using AutenticacionSegura.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSegura.Controllers
{
    [Authorize]   // todas las acciones requieren sesión iniciada
    public class PerfilController : Controller
    {
        private readonly IServicioPerfil _servicioPerfil;

        public PerfilController(IServicioPerfil servicioPerfil)
        {
            _servicioPerfil = servicioPerfil;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var perfil = await _servicioPerfil.ObtenerPerfilAsync(User);
            if (perfil == null) return RedirectToAction("IniciarSesion", "Cuenta");
            return View(perfil);
        }

        [HttpGet]
        public IActionResult CambiarContrasena() => View();

        [HttpPost]
        public async Task<IActionResult> CambiarContrasena(CambiarContrasenaVM modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var resultado = await _servicioPerfil.CambiarContrasenaAsync(User, modelo);
            if (!resultado.Exito)
            {
                foreach (var error in resultado.Errores)
                    ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Tu contraseña se cambió correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}