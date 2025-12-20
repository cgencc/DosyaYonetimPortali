using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace DosyaYonetimPortali.Models
{
    // DİKKAT: <int> YOK, sadece IdentityUser
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public virtual ICollection<UploadedFile> UploadedFiles { get; set; }
        public virtual ICollection<Folder> CreatedFolders { get; set; }
    }
}