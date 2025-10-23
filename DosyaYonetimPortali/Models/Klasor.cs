namespace DosyaYonetimPortali.Models
{
    public class Klasor
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public int? UstKlasorId { get; set; }
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        public int OlusturanKullaniciId { get; set; }
        public Kullanici OlusturanKullanici { get; set; }

        public Klasor UstKlasor { get; set; }
        public ICollection<Klasor> AltKlasorler { get; set; }

        public ICollection<Dosya> Dosyalar { get; set; }
    }
}