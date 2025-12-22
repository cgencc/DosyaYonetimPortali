using DosyaYönetimPortalı.Core.Interfaces;
using DosyaYönetimPortalı.Hubs;
using DosyaYonetimPortali.Models;
using DosyaYönetimPortalı.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace DosyaYönetimPortalı.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize] 
    public class FolderController : Controller
    {
        private readonly IRepository<Folder> _folderRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<GeneralHub> _hubContext;

        public FolderController(IRepository<Folder> folderRepository, UserManager<ApplicationUser> userManager, IHubContext<GeneralHub> hubContext)
        {
            _folderRepository = folderRepository;
            _userManager = userManager;
            _hubContext = hubContext;
        }
        public async Task<IActionResult> Index(string userId)
        {
            var currentUserId = _userManager.GetUserId(User);
            IEnumerable<Folder> folders;
            if (User.IsInRole("Admin") && !string.IsNullOrEmpty(userId))
            {
                folders = await _folderRepository.FindAsync(f => f.UserId == userId);
                var targetUser = await _userManager.FindByIdAsync(userId);
                ViewBag.Title = targetUser != null ? $"{targetUser.FirstName} {targetUser.LastName} - Klasörleri" : "Kullanıcı Klasörleri";
                ViewBag.IsAdminViewingUser = true;
                ViewBag.TargetUserId = userId;
            }
            else
            {
                folders = await _folderRepository.FindAsync(f => f.UserId == currentUserId);

                ViewBag.Title = "Klasörlerim";
                ViewBag.IsAdminViewingUser = false;
            }
            return View(folders.OrderByDescending(f => f.CreatedAt).ToList());
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,UserId")] Folder folder)
        {
            var currentUserId = _userManager.GetUserId(User);
            var currentUser = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Admin"))
            {
                if (string.IsNullOrEmpty(folder.UserId))
                {
                    folder.UserId = currentUserId;
                }
            }
            else
            {
                folder.UserId = currentUserId;
            }
            folder.CreatedAt = DateTime.Now;
            ModelState.Remove("User");
            ModelState.Remove("Files");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                await _folderRepository.AddAsync(folder);
                await _folderRepository.SaveAsync();
                string notificationMsg = $"{currentUser.FirstName} {currentUser.LastName} yeni bir klasör oluşturdu: {folder.Name}";
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", currentUser.Email, notificationMsg);

                return RedirectToAction(nameof(Index));
            }
            if (User.IsInRole("Admin"))
            {
                ViewData["UserId"] = new SelectList(_userManager.Users, "Id", "Email", folder.UserId);
            }
            return View(folder);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var folder = await _folderRepository.GetByIdAsync(id);
            if (folder == null) return NotFound();
            var currentUserId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && folder.UserId != currentUserId)
            {
                return Forbid();
            }

            return View(folder);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Folder folder)
        {
            if (id != folder.Id) return NotFound();
            var folderInDb = await _folderRepository.GetByIdAsync(id);
            if (folderInDb == null) return NotFound();
            var currentUserId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && folderInDb.UserId != currentUserId)
            {
                return Forbid();
            }
            ModelState.Remove("User");
            ModelState.Remove("Files");
            ModelState.Remove("UserId");

            if (ModelState.IsValid)
            {
                try
                {
                    folderInDb.Name = folder.Name;

                    _folderRepository.Update(folderInDb);
                    await _folderRepository.SaveAsync();
                }
                catch (Exception)
                {
                    if (await _folderRepository.GetByIdAsync(id) == null) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(folder);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var folder = await _folderRepository.GetByIdAsync(id);
            if (folder == null) return NotFound();
            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && folder.UserId != userId)
            {
                return Forbid();
            }

            _folderRepository.Remove(folder);
            await _folderRepository.SaveAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}