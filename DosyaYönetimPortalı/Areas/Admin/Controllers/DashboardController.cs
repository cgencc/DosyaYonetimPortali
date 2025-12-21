using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")] // Bu Controller'ın Admin bölgesinde olduğunu belirtir.
    [Authorize(Roles = "Admin")] // Sadece giriş yapmış kullanıcılar görebilir.
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}