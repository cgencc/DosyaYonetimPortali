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
        private readonly IWebHostEnvironment _env;

        public UserController(UserManager<ApplicationUser> userManager, ApplicationDbContext context, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            ViewBag.FolderCount = _context.Folders.Count(f => f.UserId == id);
            ViewBag.FileCount = _context.UploadedFiles.Count(f => f.Folder.UserId == id);

            return View(user);
        }
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var userFiles = _context.UploadedFiles.Include(f => f.Folder).Where(f => f.Folder.UserId == id).ToList();

            foreach (var file in userFiles)
            {
                var filePath = Path.Combine(_env.WebRootPath, "uploads", file.FileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            _context.UploadedFiles.RemoveRange(userFiles);

            var userFolders = _context.Folders.Where(f => f.UserId == id).ToList();
            _context.Folders.RemoveRange(userFolders);

            await _context.SaveChangesAsync();
            await _userManager.DeleteAsync(user);

            return RedirectToAction(nameof(Index));
        }
    }
}