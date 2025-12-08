using System.ComponentModel.DataAnnotations;

namespace DosyaYonetimPortali.Areas.Admin.Models.ViewModels
{
    public class KlasorEkleVM
    {
        [Required(ErrorMessage = "Lütfen bir klasör adı giriniz.")]
        [Display(Name = "Klasör Adı")]
        public string? Ad { get; set; }

        // Bu alan gizli olacak veya üst klasör seçimi için kullanılacak
        public int? UstKlasorId { get; set; }
    }
}