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

        public string ContentType { get; set; }
        public double FileSize { get; set; }
        public string FilePath { get; set; } 

        public DateTime UploadDate { get; set; } = DateTime.Now;
        public int FolderId { get; set; }

        [ForeignKey("FolderId")]
        public virtual Folder Folder { get; set; }
    }
}