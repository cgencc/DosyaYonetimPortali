using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,UserId")] Folder folder)
        {
            var currentUserId = _userManager.GetUserId(User);

            // EĞER ADMİN İSE
            if (User.IsInRole("Admin"))
            {
                // Dropdown'dan birini seçmediyse (yani boş bıraktıysa), klasörü KENDİNE ata.
                if (string.IsNullOrEmpty(folder.UserId))
                {
                    folder.UserId = currentUserId;
                }
                // Eğer seçtiyse zaten folder.UserId dolu geliyor, dokunma.
            }
            else
            {
                // Admin değilse mecburen kendine oluşturur
                folder.UserId = currentUserId;
            }

            // Validation temizliği (Hata almamak için)
            ModelState.Remove("User");
            ModelState.Remove("Files");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                _context.Add(folder);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Hata olursa sayfayı tekrar doldur
            if (User.IsInRole("Admin"))
            {
                ViewData["UserId"] = new SelectList(_userManager.Users, "Id", "Email", folder.UserId);
            }
            return View(folder);
        }

        // GET: Admin/Folder/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var folder = await _context.Folders.FindAsync(id);
            if (folder == null) return NotFound();

            // GÜVENLİK KONTROLÜ:
            // Eğer kullanıcı Admin DEĞİLSE ve klasör başkasınınsa erişimi engelle
            var currentUserId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && folder.UserId != currentUserId)
            {
                return Forbid(); // 403 Yetkisiz Erişim
            }

            return View(folder);
        }

        // POST: Admin/Folder/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Folder folder)
        {
            if (id != folder.Id) return NotFound();

            // Veritabanındaki gerçek veriyi çekelim (UserId'yi korumak için)
            var folderInDb = await _context.Folders.FindAsync(id);
            if (folderInDb == null) return NotFound();

            // GÜVENLİK KONTROLÜ (Tekrar):
            var currentUserId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && folderInDb.UserId != currentUserId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Sadece ismini güncelle, sahibini (UserId) değiştirme!
                    folderInDb.Name = folder.Name;

                    _context.Update(folderInDb);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Folders.Any(e => e.Id == folder.Id)) return NotFound();
                    else throw;
                }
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