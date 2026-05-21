using Microsoft.AspNetCore.Identity;

namespace EProducts.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
    }
}
