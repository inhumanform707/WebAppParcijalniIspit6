using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebAppParcijalniIspit6.Models;

namespace WebAppParcijalniIspit6.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController()
        {

        }

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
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

        public ActionResult CheckCountValue(int i)
        {
            if (i < 20)
            {
                Console.WriteLine("Great");
            }
            else
            {
                throw (new Exception("Broj je izvan raspona"));
            }

            return View();
        }
    }
}
