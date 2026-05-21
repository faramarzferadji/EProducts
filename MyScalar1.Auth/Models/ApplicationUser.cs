using Microsoft.AspNetCore.Identity;

namespace MyScalar1.Auth.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
    }
}
