using DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace DosyaYonetimPortali.Data
{
    public static class SeedData
    {
        // İki temel rolümüzü tanımlayalım
        private const string AdminRole = "Admin";
        private const string UserRole = "Kullanici";

        // Admin kullanıcısı için varsayılan bilgiler
        private const string AdminEmail = "admin@dosya.com";
        private const string AdminPassword = "Admin123*"; // Güçlü bir şifre olmalı

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<Rol>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. ROLLERİ OLUŞTURMA
            await EnsureRoleExistsAsync(roleManager, AdminRole);
            await EnsureRoleExistsAsync(roleManager, UserRole);

            // 2. ADMİN KULLANICISINI OLUŞTURMA
            var adminUser = await userManager.FindByEmailAsync(AdminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true,
                    FullName = "Sistem Yöneticisi",
                    RegisterDate = DateTime.Now
                };

                var result = await userManager.CreateAsync(newAdmin, AdminPassword);

                if (result.Succeeded)
                {
                    // Admin kullanıcısını Admin rolüne atama
                    await userManager.AddToRoleAsync(newAdmin, AdminRole);
                }
            }
        }

        // Yardımcı Metot: Rolün var olup olmadığını kontrol edip yoksa oluşturur
        private static async Task EnsureRoleExistsAsync(RoleManager<Rol> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new Rol { Name = roleName, Aciklama = $"{roleName} yetkisi" });
            }
        }
    }
}