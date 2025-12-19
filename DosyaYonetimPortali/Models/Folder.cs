using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DosyaYonetimPortali.Models
{
    public class Folder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Folder Name")]
        public string Name { get; set; } // Eski 'Ad'

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now; // Eski 'OlusturulmaTarihi'

        // Kullanıcı İlişkisi (Identity)
        public string? UserId { get; set; } // Eski 'OlusturanKullaniciId'

        [ForeignKey("UserId")]
        public virtual IdentityUser? User { get; set; }

        public virtual ICollection<UploadedFile> UploadedFiles { get; set; }
    }
}