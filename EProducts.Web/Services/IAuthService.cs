using EProducts.Web.Models;

namespace EProducts.Web.Services
{
    public interface IAuthService
    {
        Task<ResponseDTO?> RegisterAsync(RegisterRequestDTO model);
        Task<ResponseDTO?> LoginAsync(LoginRequestDTO model);
        Task<ResponseDTO?> LogoutAsync();
    }
}
