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
    [Authorize]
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
        public async Task<IActionResult> Index(int? id)
        {
            var userId = _userManager.GetUserId(User);
            var query = _context.UploadedFiles.Include(f => f.Folder).AsQueryable();
            if (id.HasValue)
            {
                query = query.Where(f => f.FolderId == id);
                var folder = await _context.Folders.FindAsync(id);
                if (folder != null && !User.IsInRole("Admin") && folder.UserId != userId)
                {
                    return RedirectToAction("Index", "Folder");
                }
            }
            else if (!User.IsInRole("Admin"))
            {
                query = query.Where(f => f.Folder.UserId == userId);
            }

            return View(await query.ToListAsync());
        }
        public IActionResult Create()
        {
            var currentUserId = _userManager.GetUserId(User);
            if (User.IsInRole("Admin"))
            {
                var rawFolders = _context.Folders
                    .Include(f => f.User)
                    .ToList();
                var allFolders = rawFolders.Select(f => new
                {
                    Id = f.Id,
                    Name = (f.UserId == currentUserId)
                            ? $"📂 [Kişisel] {f.Name}"
                            : $"👤 [{f.User?.Email}] {f.Name}"
                })
                    .OrderBy(f => f.Name)
                    .ToList();

                if (!allFolders.Any())
                {
                    TempData["Message"] = "Sistemde hiç klasör yok. Önce klasör oluşturmalısınız.";
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }

                ViewBag.FolderId = new SelectList(allFolders, "Id", "Name");
            }
            else
            {
                var userFolders = _context.Folders
                    .Where(f => f.UserId == currentUserId)
                    .ToList();

                if (!userFolders.Any())
                {
                    TempData["Message"] = "Dosya yüklemeden önce bir klasör oluşturmalısınız.";
                    return RedirectToAction("Create", "Folder", new { area = "Admin" });
                }

                ViewBag.FolderId = new SelectList(userFolders, "Id", "Name");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UploadedFile uploadedFile, IFormFile file)
        {
            if (file != null)
            {
                string uniqueName = Guid.NewGuid().ToString() + "_" + file.FileName;
                string path = Path.Combine(_env.WebRootPath, "uploads", uniqueName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                uploadedFile.FileName = uniqueName;
                uploadedFile.ContentType = file.ContentType;
                uploadedFile.FileSize = file.Length;
                uploadedFile.UploadDate = DateTime.Now;
                uploadedFile.FilePath = "/uploads/" + uniqueName;

                _context.Add(uploadedFile);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { id = uploadedFile.FolderId });
            }
            var userId = _userManager.GetUserId(User);
            var folders = User.IsInRole("Admin") ? _context.Folders : _context.Folders.Where(f => f.UserId == userId);
            ViewBag.FolderId = new SelectList(folders, "Id", "Name", uploadedFile.FolderId);

            return View(uploadedFile);
        }
        public async Task<IActionResult> Download(int id)
        {
            var file = await _context.UploadedFiles.Include(f => f.Folder).FirstOrDefaultAsync(x => x.Id == id);
            if (file == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && file.Folder.UserId != userId) return Forbid();

            string path = Path.Combine(_env.WebRootPath, "uploads", file.FileName);
            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(fileBytes, "application/octet-stream", file.FileName);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var uploadedFile = await _context.UploadedFiles
                .Include(f => f.Folder)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (uploadedFile == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && uploadedFile.Folder.UserId != userId)
            {
                return Forbid(); 
            }

            return View(uploadedFile);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var uploadedFile = await _context.UploadedFiles
                .Include(f => f.Folder)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (uploadedFile == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && uploadedFile.Folder.UserId != userId)
            {
                return Forbid();
            }
            string path = Path.Combine(_env.WebRootPath, "uploads", uploadedFile.FileName);
            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }
            _context.UploadedFiles.Remove(uploadedFile);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { id = uploadedFile.FolderId });
        }
    }
}