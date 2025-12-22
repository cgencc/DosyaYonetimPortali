using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DosyaYönetimPortalı.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] 
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalFileCount = await _context.UploadedFiles.CountAsync();
            var totalFolderCount = await _context.Folders.CountAsync();
            var totalUserCount = await _context.Users.CountAsync();
            ViewBag.TotalFiles = totalFileCount;
            ViewBag.TotalFolders = totalFolderCount;
            ViewBag.TotalUsers = totalUserCount;

            return View();
        }
    }
}