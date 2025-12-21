using Microsoft.AspNetCore.Identity;
using DosyaYonetimPortali.Models;

namespace DosyaYonetimPortali.Data
{
    public static class ContextSeed
    {
        public static async Task SeedRolesAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Rolleri Oluştur (Yoksa)
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("User"));

            // 2. Süper Admin Kullanıcısını Oluştur (Yoksa)
            var defaultUser = new ApplicationUser
            {
                UserName = "admin@admin.com",
                Email = "admin@admin.com",
                FirstName = "Süper",
                LastName = "Admin",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            if (userManager.Users.All(u => u.Id != defaultUser.Id))
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "123"); // Şifresi: 123
                    await userManager.AddToRoleAsync(defaultUser, "Admin"); // Ona Admin yetkisi ver
                    await userManager.AddToRoleAsync(defaultUser, "User");
                }
            }
        }
    }
}