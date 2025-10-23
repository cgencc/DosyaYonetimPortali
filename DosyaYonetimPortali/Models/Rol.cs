using Microsoft.AspNetCore.Identity;
namespace DosyaYonetimPortali.Models
{
    public class Rol : IdentityRole<int>
    {
        public string Aciklama { get; set; }
    }
}