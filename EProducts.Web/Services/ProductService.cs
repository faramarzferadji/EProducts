using EProducts.Web.Models;
using System.Text;
using System.Text.Json;

namespace EProducts.Web.Services
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductService> _logger;

        public ProductService(HttpClient httpClient, ILogger<ProductService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ResponseDTO?> GetAllProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Products");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                // Check if response is successful
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("API returned status code: {StatusCode}. Response: {Response}", 
                        response.StatusCode, jsonResponse);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"API Error: {response.StatusCode}. Please ensure the API is running."
                    };
                }

                // Check if response looks like JSON
                if (string.IsNullOrWhiteSpace(jsonResponse) || 
                    (!jsonResponse.TrimStart().StartsWith("{") && !jsonResponse.TrimStart().StartsWith("[")))
                {
                    _logger.LogError("API returned non-JSON response: {Response}", jsonResponse);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = "Invalid response from API. Please ensure the Products API is running at the configured URL."
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when getting all products");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Products API. Please ensure it is running."
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON deserialization error");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error parsing API response: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> GetProductByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Products/{id}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("API returned status code: {StatusCode} for product {ProductId}", 
                        response.StatusCode, id);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"API Error: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when getting product {ProductId}", id);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Products API. Please ensure it is running."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by id: {ProductId}", id);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> GetProductsByCategoryAsync(string category)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Products/category/{category}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products by category: {Category}", category);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> CreateProductAsync(ProductDto productDto)
        {
            try
            {
                // Ensure ProductId is null for new products
                productDto.ProductId = null;

                // Serialize with options to ignore null values
                var options = new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                    PropertyNameCaseInsensitive = true
                };

                var json = JsonSerializer.Serialize(productDto, options);
                _logger.LogInformation("Creating product - JSON: {Json}", json);

                var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/Products", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("API Response - Status: {StatusCode}, Content: {Content}", 
                    response.StatusCode, jsonResponse.Substring(0, Math.Min(200, jsonResponse.Length)));

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("API returned error: {StatusCode} - {Content}", 
                        response.StatusCode, jsonResponse);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"API Error: {response.StatusCode}. {jsonResponse}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when creating product");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Products API. Please ensure it is running."
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON error when creating product");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error parsing API response: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> UpdateProductAsync(int id, ProductDto productDto)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(productDto),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PutAsync($"/api/Products/{id}", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product: {ProductId}", id);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> DeleteProductAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/Products/{id}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product: {ProductId}", id);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
