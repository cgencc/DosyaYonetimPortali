using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using DosyaYonetimPortali.Core.Interfaces;
using DosyaYonetimPortali.Core.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DosyaYonetimPortali.Hubs; // Hubs ekli değilse hata verir, bunu ekle

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 2. Identity (Üyelik) Ayarları
builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// 3. Repository Servisleri
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// --- GÜNCELLENEN KISIM ---
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // <--- EKLENDİ (Identity Sayfaları İçin Şart)
builder.Services.AddSignalR();
// -------------------------

var app = builder.Build();

// Hata Yönetimi
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Rotalar
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Bu zaten vardı ama yukarıdaki servis eklenmezse çalışmaz
app.MapHub<GeneralHub>("/general-hub");

// Otomatik Admin Oluşturma
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        await DosyaYonetimPortali.Data.ContextSeed.SeedRolesAsync(userManager, roleManager);
    }
    catch (Exception ex)
    {
        // Hata olursa konsola yaz (isteğe bağlı)
        Console.WriteLine("Roller oluşturulurken hata: " + ex.Message);
    }
}

app.Run();