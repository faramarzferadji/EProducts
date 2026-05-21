using System.ComponentModel.DataAnnotations;

namespace MyScalar.Auth.Models
{
    public class AssignRoleRequestDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public bool IsAdmin { get; set; }
    }
}
