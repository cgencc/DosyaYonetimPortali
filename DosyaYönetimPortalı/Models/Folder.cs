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
        public string Name { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<UploadedFile> Files { get; set; }
    }
}