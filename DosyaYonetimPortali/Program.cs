using DosyaYonetimPortali.Data;
using DosyaYonetimPortali.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using DosyaYonetimPortali.Core.Interfaces;
using DosyaYonetimPortali.Core.Repositories;
using Microsoft.Extensions.Logging;
// Bu kýsýmdan itibaren sadece ifadeler (statements) yer alýr, 
// class Program veya static void Main yoktur.

var builder = WebApplication.CreateBuilder(args);

// Baðlantý dizesini appsettings.json dosyasýndan çekiyoruz
var connectionString = builder.Configuration.GetConnectionString("VarsayilanBaglanti") ??
    throw new InvalidOperationException("Baðlantý dizesi 'VarsayilanBaglanti' bulunamadý.");

// DbContext hizmetini SQL Server'a kayýt ediyoruz
builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity (Üyelik Sistemi) hizmetlerini kaydediyoruz
builder.Services.AddIdentity<Kullanici, Rol>()
    .AddEntityFrameworkStores<UygulamaDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Identity'nin hazýr Login/Register sayfalarýný kullanmak için RazorPages ekliyoruz
builder.Services.AddRazorPages();

// Add services to the container.
builder.Services.AddControllersWithViews();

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

// app.MapRazorPages(); Bu satýrýn app.UseRouting() ve app.UseAuthorization() arasýnda olmasý gerekir.
app.UseAuthorization(); // Identity için zorunlu

app.MapRazorPages(); // Login/Register sayfalarý için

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
        logger.LogError(ex, "Veri tabaný baþlatýlýrken bir hata oluþtu.");
    }
}

app.Run();