using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DosyaYonetimPortali.Models;

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize (Roles = "Admin")] // İleride buraya (Roles = "Admin") ekleyeceğiz!
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            // Tüm kullanıcıları listele
            var users = _userManager.Users.ToList();
            return View(users);
        }
    }
}