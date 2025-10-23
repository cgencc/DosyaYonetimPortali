namespace DosyaYonetimPortali.Models
{
    public class Dosya
    {
        public int Id { get; set; }
        public string GercekDosyaAdi { get; set; }
        public string SistemDosyaAdi { get; set; }
        public string Tur { get; set; }
        public long Boyut { get; set; }
        public DateTime YuklenmeTarihi { get; set; } = DateTime.Now;

        public int KlasorId { get; set; }
        public Klasor Klasor { get; set; }

        public int YukleyenKullaniciId { get; set; }
        public Kullanici YukleyenKullanici { get; set; }
    }
}