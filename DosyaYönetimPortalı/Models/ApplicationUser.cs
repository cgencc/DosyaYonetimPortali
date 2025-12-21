using Microsoft.AspNetCore.Identity;

namespace DosyaYonetimPortali.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Yeni eklediğimiz alan:
        public string? ProfilePicture { get; set; } // Resim yolu (Örn: /img/users/ahmet.jpg)
    }
}