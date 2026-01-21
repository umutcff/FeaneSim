using Microsoft.AspNetCore.Identity;

namespace FeaneSim.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
    }
}
