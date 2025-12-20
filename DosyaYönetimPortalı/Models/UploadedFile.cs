using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DosyaYonetimPortali.Models
{
    public class UploadedFile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        public string ContentType { get; set; } // jpg, pdf vs.
        public double FileSize { get; set; } // KB cinsinden
        public string FilePath { get; set; } // Sunucudaki yolu

        public DateTime UploadDate { get; set; } = DateTime.Now;

        // Hangi klasörde?
        public int FolderId { get; set; }

        [ForeignKey("FolderId")]
        public virtual Folder Folder { get; set; }
    }
}