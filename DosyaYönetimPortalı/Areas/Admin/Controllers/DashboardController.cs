using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DosyaYönetimPortalı.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Sadece Admin girebilir
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Sistemdeki TOPLAM dosya sayısını (herkesin yüklediği) hesapla
            var totalFileCount = await _context.UploadedFiles.CountAsync();

            // Sistemdeki TOPLAM klasör sayısını hesapla (İstersen bunu da gösterirsin)
            var totalFolderCount = await _context.Folders.CountAsync();

            // Sistemdeki TOPLAM kullanıcı sayısını hesapla
            var totalUserCount = await _context.Users.CountAsync();

            // Verileri View'a taşı
            ViewBag.TotalFiles = totalFileCount;
            ViewBag.TotalFolders = totalFolderCount;
            ViewBag.TotalUsers = totalUserCount;

            return View();
        }
    }
}