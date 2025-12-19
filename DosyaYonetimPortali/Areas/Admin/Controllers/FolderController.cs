using DosyaYonetimPortali.Core.Interfaces;
using DosyaYonetimPortali.Models;
using DosyaYonetimPortali.Areas.Admin.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class KlasorController : Controller
    {
        private readonly IRepository<Folder> _folderRepository;
        private readonly IRepository<UploadedFile> _fileRepository; // Dosya kaydı için
        private readonly IWebHostEnvironment _webHostEnvironment;   // Fiziksel kayıt için

        public KlasorController(IRepository<Folder> folderRepository,
                                IRepository<UploadedFile> fileRepository,
                                IWebHostEnvironment webHostEnvironment)
        {
            _folderRepository = folderRepository;
            _fileRepository = fileRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var folders = _folderRepository.GetAll();
            return View(folders);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(FileUploadVM model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var newFolder = new Folder
                {
                    Name = model.FolderName,
                    CreatedAt = DateTime.Now,
                    UserId = userId
                };

                _folderRepository.Add(newFolder);
                _folderRepository.Save();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // --- YENİ EKLENEN: DOSYA YÜKLEME METOTLARI ---

        [HttpGet]
        public IActionResult Upload(int folderId)
        {
            var folder = _folderRepository.GetById(folderId);
            if (folder == null) return NotFound();

            var model = new FileUploadVM
            {
                FolderId = folderId,
                FolderName = folder.Name
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Upload(FileUploadVM model)
        {
            if (ModelState.IsValid)
            {
                // 1. Dosya Uzantısı ve Adını Ayarla
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.File.FileName);
                string uploadPath = Path.Combine(wwwRootPath, "uploads");

                // Klasör yoksa oluştur
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // 2. Dosyayı Sunucuya Kaydet (Fiziksel)
                using (var fileStream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
                {
                    model.File.CopyTo(fileStream);
                }

                // 3. Veritabanına Kaydet
                var uploadedFile = new UploadedFile
                {
                    FileName = model.File.FileName,
                    Extension = Path.GetExtension(model.File.FileName),
                    ContentType = model.File.ContentType,
                    FileSize = Math.Round((double)model.File.Length / 1024, 2), // KB cinsinden
                    FilePath = @"/uploads/" + fileName,
                    FolderId = model.FolderId,
                    UploadDate = DateTime.Now
                };

                _fileRepository.Add(uploadedFile);
                _fileRepository.Save();

                return RedirectToAction("Details", new { id = model.FolderId });
            }
            return View(model);
        }

        // Klasör Detayı (İçindeki dosyaları görmek için)
        public IActionResult Details(int id)
        {
            // Burada o klasöre ait dosyaları da çekmemiz gerekecek
            // Repository pattern'de Include olmadığı için şimdilik manuel filtreleyebiliriz veya LazyLoading açabiliriz.
            // Şimdilik sadece klasörü gönderelim, View tarafında dosyaları listeleriz.

            var folder = _folderRepository.GetById(id);
            // EF Core Lazy Loading veya Eager Loading ayarı yapmadığımız için dosyalar gelmeyebilir.
            // Bunu düzeltmek için Repository'e "Include" özelliği eklememiz gerekebilir ama şimdilik basit gidelim.

            return View(folder);
        }

        public IActionResult Delete(int id)
        {
            var folder = _folderRepository.GetById(id);
            if (folder != null)
            {
                _folderRepository.Delete(id);
                _folderRepository.Save();
            }
            return RedirectToAction("Index");
        }
    }
}