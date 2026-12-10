using EventMgmtRegn.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EventMgmtRegn.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return User.Identity?.IsAuthenticated == true
                ? RedirectToAction("Index", "Dashboard")
                : RedirectToAction("Login", "Account");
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
