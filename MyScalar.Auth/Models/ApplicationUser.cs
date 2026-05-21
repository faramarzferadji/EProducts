using Microsoft.AspNetCore.Identity;

namespace MyScalar.Auth.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Name { get; set; }
    }
}

