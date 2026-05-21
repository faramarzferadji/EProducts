using MyScalar.Auth.Models;

namespace MyScalar.Auth.Service.IService
{
    public interface IAuthService
    {
        Task<ResponseDTO> RegisterAsync(RegisterRequestDTO registerRequest);
        Task<ResponseDTO> LoginAsync(LoginRequestDTO loginRequest);
        Task<ResponseDTO> AssignRoleAsync(string email, bool isAdmin);
    }
}
