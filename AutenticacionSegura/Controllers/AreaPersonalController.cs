using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacionSegura.Controllers
{
    [Authorize]   // solo usuarios autenticados
    public class AreaPersonalController : Controller
    {
        public IActionResult Index() => View();
    }
}
