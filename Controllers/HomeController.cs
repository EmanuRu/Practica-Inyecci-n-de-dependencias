using System.Diagnostics;
using IntectandoDependencias.Models;
using IntectandoDependencias.Services;
using Microsoft.AspNetCore.Mvc;

namespace IntectandoDependencias.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public readonly MensajeInterfaz _mensaje;
        public HomeController(ILogger<HomeController> logger, MensajeInterfaz msj)
        {
            _logger = logger;
            _mensaje = msj;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Mensaje(string Mensaje) 
        {
            TempData["Mensaje"] = _mensaje.MostrarMensaje(Mensaje);
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
