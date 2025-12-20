using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DosyaYonetimPortali.Core.Interfaces; // Repository'leri tanıyabilmesi için
using DosyaYonetimPortali.Models;

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")] // Bu Controller'ın Admin bölgesinde olduğunu belirtir
    [Authorize]     // Sadece giriş yapmış kullanıcılar girebilir
    public class FolderController : Controller
    {
        private readonly IRepository<Folder> _folderRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public FolderController(IRepository<Folder> folderRepository, UserManager<ApplicationUser> userManager)
        {
            _folderRepository = folderRepository;
            _userManager = userManager;
        }

        // 1. Klasörleri Listeleme Sayfası
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            // Sadece giriş yapan kullanıcının (user.Id) klasörlerini getir
            var folders = _folderRepository.Find(x => x.UserId == user.Id);

            // Tarihe göre yeniden eskiye sırala
            return View(folders.OrderByDescending(x => x.CreatedAt));
        }

        // 2. Yeni Klasör Oluşturma Sayfası (Görüntü)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Folder folder)
        {
            // --- GÜNCELLENEN KISIM ---
            // Sistem bu alanların boş olmasına takılmasın:
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("Files"); // <-- EKLENEN SATIR BU (Hatayı çözen kısım)
                                        // -------------------------

            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                folder.UserId = user.Id;
                folder.CreatedAt = DateTime.Now;

                _folderRepository.Add(folder);
                _folderRepository.Save();

                return RedirectToAction("Index");
            }

            return View(folder);
        }

        // 4. Klasör Silme İşlemi
        public IActionResult Delete(int id)
        {
            var folder = _folderRepository.GetById(id);
            if (folder != null)
            {
                _folderRepository.Remove(folder);
                _folderRepository.Save();
            }
            return RedirectToAction("Index");
        }
    }
}