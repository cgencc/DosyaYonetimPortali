using System.ComponentModel.DataAnnotations;

namespace DosyaYonetimPortali.Areas.Admin.Models.ViewModels
{
    public class FileUploadVM
    {
        [Required]
        public int FolderId { get; set; }

        public string? FolderName { get; set; }

        [Required(ErrorMessage = "Please select a file.")]
        [Display(Name = "Select File")]
        public IFormFile File { get; set; }
    }
}