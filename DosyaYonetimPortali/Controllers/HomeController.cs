using DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DosyaYonetimPortali.Controllers
{
    [Authorize] // <--- BU SATIR SÝTEYÝ KÝLÝTLER, DÝREKT LOGIN'E ATAR
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Eðer kullanýcý giriþ yapmýþsa direkt Admin Paneline gitsin
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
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