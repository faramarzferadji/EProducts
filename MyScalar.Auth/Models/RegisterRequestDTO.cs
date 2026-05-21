using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyScalar.Auth.Models
{
    public class RegisterRequestDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Determines if the user should be registered as Admin (true) or Customer (false)
        /// Default: false (Customer) - Public registration always creates Customer accounts
        /// </summary>
        [DefaultValue(false)]
        [JsonPropertyName("isAdmin")]
        public bool IsAdmin { get; set; } = false;
    }
}
