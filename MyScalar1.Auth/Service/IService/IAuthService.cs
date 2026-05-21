using MyScalar1.Auth.Models;

namespace MyScalar1.Auth.Service.IService
{
    public interface IAuthService
    {
        Task<ResponseDTO> RegisterAsync(RegisterRequestDTO model);
        Task<ResponseDTO> AssignRoleAsync(string email, bool isAdmin);
    }
}
