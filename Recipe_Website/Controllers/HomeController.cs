using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Recipe_Website.Models;

namespace Recipe_Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Landing page (search + browse recipes)
        public IActionResult Index()
        {
            return View();
        }

        // Simple privacy page (you can leave or customize)
        public IActionResult Privacy()
        {
            return View();
        }

        // ?? Login page
        public IActionResult Login()
        {
            return View();
        }

        // ?? Register page
        public IActionResult Register()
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
