using EProducts.Web.Models;
using System.Text;
using System.Text.Json;

namespace EProducts.Web.Services
{
    public class CartService : ICartService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CartService> _logger;

        public CartService(HttpClient httpClient, ILogger<CartService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ResponseDTO?> GetCartByUserIdAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Cart/{userId}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to get cart for user {UserId}. Status: {StatusCode}", userId, response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to retrieve cart. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart for user {UserId}", userId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> UpsertCartAsync(CartDto cartDto)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(cartDto),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/Cart", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to upsert cart. Status: {StatusCode}", response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to update cart. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting cart");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> RemoveFromCartAsync(int cartDetailsId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/Cart/{cartDetailsId}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to remove item {CartDetailsId} from cart. Status: {StatusCode}", cartDetailsId, response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to remove item. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing item {CartDetailsId} from cart", cartDetailsId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> ClearCartAsync(string userId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/Cart/Clear/{userId}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to clear cart for user {UserId}. Status: {StatusCode}", userId, response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to clear cart. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cart for user {UserId}", userId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
