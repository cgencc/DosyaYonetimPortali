using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DosyaYonetimPortali.Core.Interfaces;
using DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.SignalR; // SignalR Kütüphanesi
using DosyaYonetimPortali.Hubs;     // Hub Klasörü

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class UploadedFileController : Controller
    {
        private readonly IRepository<UploadedFile> _fileRepository;
        private readonly IRepository<Folder> _folderRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<GeneralHub> _hubContext; // 1. SignalR Bağlantısı

        public UploadedFileController(
            IRepository<UploadedFile> fileRepository,
            IRepository<Folder> folderRepository,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env,
            IHubContext<GeneralHub> hubContext) // 2. Constructor'a ekledik
        {
            _fileRepository = fileRepository;
            _folderRepository = folderRepository;
            _userManager = userManager;
            _env = env;
            _hubContext = hubContext; // 3. Atamasını yaptık
        }

        // 1. Bir klasörün içindeki dosyaları listele
        public IActionResult Index(int folderId)
        {
            var folder = _folderRepository.GetById(folderId);
            if (folder == null) return NotFound();

            ViewBag.FolderName = folder.Name;
            ViewBag.FolderId = folderId;

            var files = _fileRepository.Find(x => x.FolderId == folderId).OrderByDescending(x => x.UploadDate);
            return View(files);
        }

        // 2. Dosya Yükleme Sayfası
        public async Task<IActionResult> Create(int? folderId)
        {
            var user = await _userManager.GetUserAsync(User);
            var folders = _folderRepository.Find(x => x.UserId == user.Id);

            ViewBag.Folders = new SelectList(folders, "Id", "Name", folderId);
            return View();
        }

        // 3. Dosya Yükleme İşlemi (POST)
        [HttpPost]
        public async Task<IActionResult> Create(UploadedFile model, IFormFile file)
        {
            ModelState.Remove("Folder");
            ModelState.Remove("FilePath");
            ModelState.Remove("FileName");
            ModelState.Remove("ContentType");

            if (file != null && ModelState.IsValid)
            {
                string uniqueName = Guid.NewGuid().ToString() + "_" + file.FileName;
                string uploadFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                string filePath = Path.Combine(uploadFolder, uniqueName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                model.FileName = file.FileName;
                model.FilePath = "/uploads/" + uniqueName;
                model.ContentType = file.ContentType;
                model.FileSize = Math.Round((double)file.Length / 1024, 2);
                model.UploadDate = DateTime.Now;

                _fileRepository.Add(model);
                _fileRepository.Save();

                // --- SIGNALR TETİKLEME (YÜKLEME) ---
                // Veritabanındaki toplam dosya sayısını alıp anlık gönderiyoruz
                var totalFileCount = _fileRepository.GetAll().Count();
                await _hubContext.Clients.All.SendAsync("ReceiveFileCount", totalFileCount);
                // -----------------------------------

                return RedirectToAction("Index", new { folderId = model.FolderId });
            }

            var user = await _userManager.GetUserAsync(User);
            ViewBag.Folders = new SelectList(_folderRepository.Find(x => x.UserId == user.Id), "Id", "Name", model.FolderId);
            return View(model);
        }

        // 4. Dosya Silme (Burası Async oldu çünkü SignalR bekleyeceğiz)
        public async Task<IActionResult> Delete(int id)
        {
            var file = _fileRepository.GetById(id);
            if (file != null)
            {
                string fullPath = Path.Combine(_env.WebRootPath, file.FilePath.TrimStart('/'));
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

                int folderId = file.FolderId;
                _fileRepository.Remove(file);
                _fileRepository.Save();

                // --- SIGNALR TETİKLEME (SİLME) ---
                // Silince de sayaç düşsün diye buraya da ekledik
                var totalFileCount = _fileRepository.GetAll().Count();
                await _hubContext.Clients.All.SendAsync("ReceiveFileCount", totalFileCount);
                // --------------------------------

                return RedirectToAction("Index", new { folderId = folderId });
            }
            return RedirectToAction("Index", "Folder");
        }
    }
}