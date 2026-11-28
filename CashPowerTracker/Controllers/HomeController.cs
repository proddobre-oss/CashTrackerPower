using System.Diagnostics;
using CashPowerTracker.Models;
using Microsoft.AspNetCore.Mvc;

namespace CashPowerTracker.Controllers
{
    public class HomeController : Controller
    {
        // GET: / (Home/Dashboard)
        public IActionResult Index()
        {
            return View();
        }

        // Friendly page for errors such as 404 Not Found.
        [Route("Home/StatusCode/{code:int}")]
        public IActionResult StatusCodePage(int code)
        {
            ViewData["Code"] = code;
            return View("StatusCode");
        }

        // Friendly page for unexpected errors.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
