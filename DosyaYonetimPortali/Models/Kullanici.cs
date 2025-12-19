using Microsoft.AspNetCore.Identity;
namespace DosyaYonetimPortali.Models
{
    public class Kullanici : IdentityUser<int>
    {
        public string AdSoyad { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Navigation Properties için using System.Collections.Generic; ve using System.Linq; gereklidir
        public ICollection<UploadedFile> YukledigiDosyalar { get; set; }
        public ICollection<Folder> OlusturduguKlasorler { get; set; }
    }
}