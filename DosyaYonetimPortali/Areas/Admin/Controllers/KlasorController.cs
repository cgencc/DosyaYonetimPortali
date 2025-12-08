using DosyaYonetimPortali.Core.Interfaces;
using DosyaYonetimPortali.Models;
using DosyaYonetimPortali.Areas.Admin.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetimPortali.Areas.Admin.Controllers
{
    [Area("Admin")]
    // [Route("Admin/Klasor")] <--- BU SATIR KALDIRILDI! Çakışmaya neden oluyordu.
    // [Authorize(Roles = "Admin")] 
    public class KlasorController : Controller
    {
        private readonly IRepository<Klasor> _klasorRepository;

        public KlasorController(IRepository<Klasor> klasorRepository)
        {
            _klasorRepository = klasorRepository;
        }

        // Metot üzerinde Route attribute'u YOK. Varsayılan Index metodu olarak çalışacak.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var klasorler = await _klasorRepository.GetAll().ToListAsync();

            // Index View adını sabitlemek doğru bir karardır.
            return View("Index", klasorler);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Klasör Ekleme İşlemi (AJAX ile çağrılacak)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KlasorEkleVM model)
        {
            if (ModelState.IsValid)
            {
                // Giriş yapan kullanıcının ID'sini alıyoruz (Örnek kod)
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

                var yeniKlasor = new Klasor
                {
                    Ad = model.Ad,
                    UstKlasorId = model.UstKlasorId,
                    OlusturanKullaniciId = userId,
                    OlusturulmaTarihi = DateTime.Now
                };

                await _klasorRepository.AddAsync(yeniKlasor);

                // AJAX'a başarılı yanıt dönüyoruz
                return Json(new { success = true, message = "Klasör başarıyla oluşturuldu." });
            }

            // Hata varsa AJAX'a hataları dönüyoruz
            return Json(new { success = false, message = "Lütfen alanları kontrol ediniz." });
        }
    }
}