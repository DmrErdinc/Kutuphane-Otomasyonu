using Microsoft.AspNetCore.Identity;

namespace KutuphaneOtomasyon_Entity.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string AdSoyad { get; set; } = string.Empty;
    }
}
