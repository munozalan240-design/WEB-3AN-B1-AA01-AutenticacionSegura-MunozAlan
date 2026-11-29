using AutenticacionSegura.Models;
using AutenticacionSegura.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSegura.Controllers
{
    public class CuentaController : Controller
    {
        private readonly IServicioCuenta _servicioCuenta;

        public CuentaController(IServicioCuenta servicioCuenta)
        {
            _servicioCuenta = servicioCuenta;
        }

        // ===== REGISTRO =====
        [HttpGet, AllowAnonymous]
        public IActionResult Registrarse() => View();

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Registrarse(RegistroVM modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var resultado = await _servicioCuenta.RegistrarAsync(modelo);
            if (!resultado.Exito)
            {
                foreach (var error in resultado.Errores)
                    ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Cuenta creada correctamente. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(IniciarSesion));
        }

        // ===== INICIAR SESIÓN =====
        [HttpGet, AllowAnonymous]
        public IActionResult IniciarSesion(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> IniciarSesion(IniciarSesionVM modelo, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(modelo);

            var resultado = await _servicioCuenta.IniciarSesionAsync(modelo);

            if (resultado == ResultadoLogin.Exito)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);
                return RedirectToAction("Index", "AreaPersonal");
            }

            if (resultado == ResultadoLogin.Bloqueado)
                ModelState.AddModelError(string.Empty, "Cuenta bloqueada temporalmente por varios intentos fallidos. Intenta en unos minutos.");
            else
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");

            return View(modelo);
        }

        // ===== CERRAR SESIÓN =====
        [HttpPost, Authorize]
        public async Task<IActionResult> CerrarSesion()
        {
            await _servicioCuenta.CerrarSesionAsync();
            return RedirectToAction(nameof(IniciarSesion));
        }

        // ===== OLVIDÉ MI CONTRASEÑA =====
        [HttpGet, AllowAnonymous]
        public IActionResult OlvideContrasena() => View();

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> OlvideContrasena(OlvideContrasenaVM modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            await _servicioCuenta.SolicitarRecuperacionAsync(modelo.Correo,
                (id, token) => Url.Action(nameof(RestablecerContrasena), "Cuenta",
                                          new { id, token }, Request.Scheme)!);

            // Mismo mensaje exista o no el correo (no revelar usuarios)
            TempData["Mensaje"] = "Si el correo está registrado, recibirás un enlace para restablecer tu contraseña. Revisa también la carpeta de spam.";
            return RedirectToAction(nameof(OlvideContrasena));
        }

        // ===== RESTABLECER CONTRASEÑA =====
        [HttpGet, AllowAnonymous]
        public IActionResult RestablecerContrasena(string? id, string? token)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(token))
                return RedirectToAction(nameof(IniciarSesion));

            return View(new RestablecerContrasenaVM { UsuarioId = id, Token = token });
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> RestablecerContrasena(RestablecerContrasenaVM modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var resultado = await _servicioCuenta.RestablecerContrasenaAsync(modelo);
            if (!resultado.Exito)
            {
                foreach (var error in resultado.Errores)
                    ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Contraseña actualizada. Ya puedes iniciar sesión con tu nueva contraseña.";
            return RedirectToAction(nameof(IniciarSesion));
        }

        // ===== ACCESO DENEGADO =====
        [HttpGet, AllowAnonymous]
        public IActionResult AccesoDenegado() => View();
    }
}