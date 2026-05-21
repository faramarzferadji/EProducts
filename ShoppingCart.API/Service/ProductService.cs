using ShoppingCart.API.Models.Dto;
using ShoppingCart.API.Service.Iservice;
using System.Text.Json;

namespace ShoppingCart.API.Service
{
    public class ProductService : IProductService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IHttpClientFactory httpClientFactory, ILogger<ProductService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<ResponseDto?> GetProductByIdAsync(int productId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("Product");
                var response = await client.GetAsync($"/api/Products/{productId}");
                var apiContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to get product {ProductId}. Status: {StatusCode}", 
                        productId, response.StatusCode);
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Failed to retrieve product. Status: {response.StatusCode}"
                    };
                }

                var apiResponse = JsonSerializer.Deserialize<ResponseDto>(apiContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return apiResponse;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when getting product {ProductId}", productId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Products API. Please ensure it is running."
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON deserialization error for product {ProductId}", productId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error parsing API response: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product {ProductId}", productId);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
