using Microsoft.AspNetCore.Identity;
using DosyaYonetimPortali.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DosyaYonetimPortali.Data
{
    public static class ContextSeed
    {
        public static async Task SeedRolesAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Rolleri Oluştur (Yoksa)
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole("User"));

            // 2. Admin kullanıcısını bul
            var adminUser = await userManager.FindByEmailAsync("admin@admin.com");

            // Eğer Admin yoksa sıfırdan oluştur
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@admin.com",
                    Email = "admin@admin.com",
                    FirstName = "Süper",
                    LastName = "Admin",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    ProfilePicture = "/img/undraw_profile.svg"
                };
                await userManager.CreateAsync(adminUser, "123456");
            }

            // 3. BURASI ÇOK ÖNEMLİ: Kullanıcı var olsa bile Admin Yetkisi yoksa VER!
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // İstersen User yetkisi de ver (Normal panel özelliklerini de görsün diye)
            if (!await userManager.IsInRoleAsync(adminUser, "User"))
            {
                await userManager.AddToRoleAsync(adminUser, "User");
            }
        }
    }
}