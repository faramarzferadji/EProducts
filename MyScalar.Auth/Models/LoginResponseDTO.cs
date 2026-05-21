namespace MyScalar.Auth.Models
{
    public class LoginResponseDTO
    {
        public UserDTO User { get; set; } = new();
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
    }
}
