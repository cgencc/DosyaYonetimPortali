using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DosyaYonetimPortali.Models;

namespace DosyaYonetimPortali.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager; // Rol kontrolü için eklendi
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<ApplicationUser> signInManager, ILogger<LoginModel> logger, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userManager = userManager; // Dependency Injection ile aldık
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Beni Hatırla?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                // Giriş yaparken Email kullanıyoruz
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Kullanıcı giriş yaptı.");

                    // --- ÖZEL YÖNLENDİRME KODU (BAŞLANGIÇ) ---

                    // Giriş yapan kullanıcıyı bul
                    var user = await _userManager.FindByEmailAsync(Input.Email);

                    if (user != null)
                    {
                        // Kullanıcının rollerini getir
                        var roles = await _userManager.GetRolesAsync(user);

                        // Eğer "Admin" rolüne sahipse Admin Paneline gönder
                        if (roles.Contains("Admin"))
                        {
                            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                        }
                        else
                        {
                            // Değilse (Standart User) Kullanıcı Paneline gönder
                            return RedirectToAction("Index", "Dashboard", new { area = "Panel" });
                        }
                    }

                    // Herhangi bir sorun olursa varsayılan yere git
                    return LocalRedirect(returnUrl);
                    // -------------------------------------------
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Giriş başarısız. Email veya şifre hatalı.");
                    return Page();
                }
            }
            return Page();
        }
    }
}