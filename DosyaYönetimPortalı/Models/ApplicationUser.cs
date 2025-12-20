using Microsoft.AspNetCore.Identity;

namespace DosyaYonetimPortali.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        // İlişkiler
        public virtual ICollection<Folder> Folders { get; set; }
    }
}