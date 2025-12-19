using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DosyaYonetimPortali.Models
{
    public class UploadedFile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "File Name")]
        public string FileName { get; set; }

        [Display(Name = "Extension")]
        public string Extension { get; set; } // .jpg, .pdf

        [Display(Name = "Content Type")]
        public string ContentType { get; set; } // image/jpeg, application/pdf

        [Required]
        [Display(Name = "File Path")]
        public string FilePath { get; set; } // stored path like /uploads/guid.jpg

        [Display(Name = "File Size (KB)")]
        public double FileSize { get; set; }

        [Display(Name = "Upload Date")]
        public DateTime UploadDate { get; set; } = DateTime.Now;

        // Foreign Key for Folder
        public int FolderId { get; set; }

        [ForeignKey("FolderId")]
        public virtual Folder Folder { get; set; }
    }
}