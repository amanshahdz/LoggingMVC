using System.Diagnostics;
using LoggingMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoggingMVC.Controllers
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
            try
            {
                ViewBag.UserName = HttpContext.Session.GetString("UserName");
                ViewBag.Role = HttpContext.Session.GetString("Role");
            }
            catch (Exception ex)
            { 
                return View("Error");
            }
            return View();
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
