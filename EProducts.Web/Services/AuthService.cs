using EProducts.Web.Models;
using System.Text;
using System.Text.Json;

namespace EProducts.Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseDTO?> RegisterAsync(RegisterRequestDTO model)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(model),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/Auth/register", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> LoginAsync(LoginRequestDTO model)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(model),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/Auth/login", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> LogoutAsync()
        {
            try
            {
                var response = await _httpClient.PostAsync("/api/Auth/logout", null);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
