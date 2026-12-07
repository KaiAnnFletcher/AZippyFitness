
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AZippyFitness.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

      
    }
}