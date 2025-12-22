using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DosyaYonetimPortali.Models;
using DosyaYonetimPortali.Data;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env; // Dosyaları silmek için lazım

        public UserController(UserManager<ApplicationUser> userManager, ApplicationDbContext context, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _context = context;
            _env = env;
        }

        // KULLANICI LİSTESİ
        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        // KULLANICI DETAYLARI
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Kullanıcının kaç klasörü ve dosyası var onu da hesaplayalım
            ViewBag.FolderCount = _context.Folders.Count(f => f.UserId == id);
            ViewBag.FileCount = _context.UploadedFiles.Count(f => f.Folder.UserId == id);

            return View(user);
        }

        // KULLANICI SİLME (ONAY EKRANI)
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // KULLANICI SİLME (İŞLEMİ YAPAN KISIM)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // --- 1. KULLANICININ DOSYALARINI FİZİKSEL OLARAK SİL ---
            var userFiles = _context.UploadedFiles.Include(f => f.Folder).Where(f => f.Folder.UserId == id).ToList();

            foreach (var file in userFiles)
            {
                var filePath = Path.Combine(_env.WebRootPath, "uploads", file.FileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath); // Sunucudan sildik
                }
            }

            // --- 2. VERİTABANINDAN TEMİZLİK ---
            // Entity Framework Cascade Delete açıksa klasörleri silince dosyalar da gider.
            // Ama biz garanti olsun diye önce dosyaları, sonra klasörleri siliyoruz.
            _context.UploadedFiles.RemoveRange(userFiles);

            var userFolders = _context.Folders.Where(f => f.UserId == id).ToList();
            _context.Folders.RemoveRange(userFolders);

            await _context.SaveChangesAsync(); // Veritabanı dosya/klasör temizliği bitti

            // --- 3. KULLANICIYI SİL ---
            await _userManager.DeleteAsync(user);

            return RedirectToAction(nameof(Index));
        }
    }
}