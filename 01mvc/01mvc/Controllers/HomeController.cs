using System.Diagnostics;
using _01mvc.Models;
using _01mvc.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace _01mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            DateTime fechaActual = DateTime.Now;
            String saludo;
            Persona persona = new Persona(1, "Ruben", "Carrasco", 18);

            if (fechaActual.Hour < 12)
            {
                saludo = "Buenos días";
            }
            else if (fechaActual.Hour < 20)
            {
                saludo = "Buenas tardes";
            }
            else
            {
                saludo = "Buenas noches";
            }

            ViewData["Saludo"] = saludo;
            ViewBag.FechaActual = fechaActual;

            return View(persona);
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
