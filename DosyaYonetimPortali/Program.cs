using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using DosyaYonetimPortali.Core.Interfaces;
using DosyaYonetimPortali.Core.Repositories;
using Microsoft.Extensions.Logging;
// Bu k�s�mdan itibaren sadece ifadeler (statements) yer al�r, 
// class Program veya static void Main yoktur.

var builder = WebApplication.CreateBuilder(args);

// Ba�lant� dizesini appsettings.json dosyas�ndan �ekiyoruz
var connectionString = builder.Configuration.GetConnectionString("VarsayilanBaglanti") ??
    throw new InvalidOperationException("Ba�lant� dizesi 'VarsayilanBaglanti' bulunamad�.");

// DbContext hizmetini SQL Server'a kay�t ediyoruz
builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlServer(connectionString));


// Identity (�yelik Sistemi) hizmetlerini kaydediyoruz
builder.Services.AddIdentity<Kullanici, Rol>(options =>
{
    // Kullanıcı adı ve e-posta benzersiz olmalı
    options.User.RequireUniqueEmail = true;
    // Hesap onayını şimdilik zorunlu tutmuyoruz (Geliştirme için kolaylık)
    options.SignIn.RequireConfirmedAccount = false;

})
.AddEntityFrameworkStores<UygulamaDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Identity'nin haz�r Login/Register sayfalar�n� kullanmak i�in RazorPages ekliyoruz
builder.Services.AddRazorPages();

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Bu, yetkilendirme filtresini genel olarak ekleyebiliriz (şimdilik bu satırı boş bırakın).
    // options.Filters.Add(new AuthorizeFilter());
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// app.MapRazorPages(); Bu sat�r�n app.UseRouting() ve app.UseAuthorization() aras�nda olmas� gerekir.
app.UseAuthorization(); // Identity i�in zorunlu

app.MapRazorPages(); // Login/Register sayfalar� i�in

app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    try
    {
        await SeedData.InitializeAsync(serviceProvider);
    }
    catch (Exception ex)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veri taban� ba�lat�l�rken bir hata olu�tu.");
    }
}

app.Run();