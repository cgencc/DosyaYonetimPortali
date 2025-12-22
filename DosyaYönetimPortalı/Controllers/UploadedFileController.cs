using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DosyaYönetimPortalı.Controllers
{
    [Authorize] // Sadece giriş yapmış olması yeterli
    public class UploadedFileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<ApplicationUser> _userManager;

        public UploadedFileController(ApplicationDbContext context, IWebHostEnvironment env, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _env = env;
            _userManager = userManager;
        }

        // DOSYA LİSTESİ (Bir klasörün içindeki dosyalar)
        public async Task<IActionResult> Index(int? id) // id = FolderId
        {
            var userId = _userManager.GetUserId(User);
            var query = _context.UploadedFiles.Include(f => f.Folder).AsQueryable();

            // Eğer belirli bir klasöre tıklandıysa filtrele
            if (id.HasValue)
            {
                query = query.Where(f => f.FolderId == id);

                // Güvenlik: Kullanıcı başkasının klasörüne URL'den girmesin
                var folder = await _context.Folders.FindAsync(id);
                if (folder != null && !User.IsInRole("Admin") && folder.UserId != userId)
                {
                    return RedirectToAction("Index", "Folder"); // Yetkisiz giriş, geri at
                }
            }
            else if (!User.IsInRole("Admin"))
            {
                // Klasör seçilmediyse sadece kendi dosyalarımı göster
                query = query.Where(f => f.Folder.UserId == userId);
            }

            return View(await query.ToListAsync());
        }

        // DOSYA YÜKLEME SAYFASI
        // DOSYA YÜKLEME SAYFASI
        public IActionResult Create()
        {
            var userId = _userManager.GetUserId(User);
            IQueryable<Folder> folders = _context.Folders;

            // Dropdown'da sadece KENDİ klasörleri çıksın
            if (!User.IsInRole("Admin"))
            {
                folders = folders.Where(f => f.UserId == userId);
            }

            // Eğer hiç klasörü yoksa önce klasör oluşturmaya gönder
            if (!folders.Any())
            {
                TempData["Message"] = "Dosya yüklemeden önce bir klasör oluşturmalısınız.";

                // --- HATAYI DÜZELTEN KISIM BURASI ---
                // Seni "Admin" panelindeki klasör oluşturma sayfasına yönlendiriyoruz
                return RedirectToAction("Create", "Folder", new { area = "Admin" });
                // -------------------------------------
            }

            ViewBag.FolderId = new SelectList(folders, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UploadedFile uploadedFile, IFormFile file)
        {
            if (file != null)
            {
                // 1. Dosyayı Sunucuya Kaydet
                string uniqueName = Guid.NewGuid().ToString() + "_" + file.FileName;
                string path = Path.Combine(_env.WebRootPath, "uploads", uniqueName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 2. Veritabanı Bilgilerini Hazırla
                uploadedFile.FileName = uniqueName;
                uploadedFile.ContentType = file.ContentType;
                uploadedFile.FileSize = file.Length;
                uploadedFile.UploadDate = DateTime.Now;

                // --- İŞTE HATAYI ÇÖZEN KOD BURASI ---
                uploadedFile.FilePath = "/uploads/" + uniqueName;
                // ------------------------------------

                _context.Add(uploadedFile);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { id = uploadedFile.FolderId });
            }

            // Hata olursa formu tekrar doldur
            var userId = _userManager.GetUserId(User);
            var folders = User.IsInRole("Admin") ? _context.Folders : _context.Folders.Where(f => f.UserId == userId);
            ViewBag.FolderId = new SelectList(folders, "Id", "Name", uploadedFile.FolderId);

            return View(uploadedFile);
        }

        // Dosya İndirme
        public async Task<IActionResult> Download(int id)
        {
            var file = await _context.UploadedFiles.Include(f => f.Folder).FirstOrDefaultAsync(x => x.Id == id);
            if (file == null) return NotFound();

            // Yetki Kontrolü
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && file.Folder.UserId != userId) return Forbid();

            string path = Path.Combine(_env.WebRootPath, "uploads", file.FileName);
            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(fileBytes, "application/octet-stream", file.FileName); // Orijinal ismini indirirken kullan
        }
    }
}