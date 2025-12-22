using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize] // DİKKAT: 'Roles = "Admin"' kısmını sildik. Artık herkes girebilir.
    public class FolderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FolderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // KLASÖR LİSTELEME
        public async Task<IActionResult> Index(string userId)
        {
            var currentUserId = _userManager.GetUserId(User);
            IQueryable<Folder> folders = _context.Folders;

            // Eğer Admin giriş yapmışsa ve URL'de ?userId=... varsa O KİŞİNİN klasörlerini getir.
            if (User.IsInRole("Admin") && !string.IsNullOrEmpty(userId))
            {
                folders = folders.Where(f => f.UserId == userId);

                // Hangi kullanıcıya bakıyoruz? Bilgisini View'a taşıyalım.
                var targetUser = await _userManager.FindByIdAsync(userId);
                ViewBag.Title = targetUser != null ? $"{targetUser.FirstName} {targetUser.LastName} - Klasörleri" : "Kullanıcı Klasörleri";
                ViewBag.IsAdminViewingUser = true; // View tarafında anlamak için bayrak
                ViewBag.TargetUserId = userId;
            }
            else
            {
                // Aksi halde (Admin kendi paneline girdiyse veya Normal User ise) SADECE KENDİ klasörleri.
                folders = folders.Where(f => f.UserId == currentUserId);
                ViewBag.Title = "Klasörlerim";
                ViewBag.IsAdminViewingUser = false;
            }

            return View(await folders.OrderByDescending(f => f.CreatedAt).ToListAsync());
        }

        // YENİ KLASÖR SAYFASI
        public IActionResult Create()
        {
            return View();
        }

        // YENİ KLASÖR KAYDETME
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Folder folder)
        {
            if (ModelState.IsValid)
            {
                // Klasörü oluşturan kullanıcıyı ata
                folder.UserId = _userManager.GetUserId(User);
                folder.CreatedAt = DateTime.Now;

                _context.Add(folder);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(folder);
        }

        // SİLME İŞLEMİ
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var folder = await _context.Folders.FindAsync(id);
            if (folder == null) return NotFound();

            // Başkasının klasörünü silmeye çalışıyorsa engelle (Admin hariç)
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && folder.UserId != userId)
            {
                return Forbid(); // Erişim engellendi
            }

            // Klasörü ve içindeki dosyaları veritabanından sil
            var files = _context.UploadedFiles.Where(f => f.FolderId == id);
            _context.UploadedFiles.RemoveRange(files);
            _context.Folders.Remove(folder);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}