using EProducts.Web.Models;
using System.Text;
using System.Text.Json;

namespace EProducts.Web.Services
{
    public class OrderService : IOrderService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OrderService> _logger;

        public OrderService(HttpClient httpClient, ILogger<OrderService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ResponseDTO?> CreateOrderAsync(OrderHeaderDto orderDto)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(orderDto),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/Orders", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to create order. Status: {StatusCode}", response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to create order. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when creating order");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Order API. Please ensure it is running."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> GetAllOrdersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/Orders");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to get orders. Status: {StatusCode}", response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to retrieve orders. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when getting orders");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Order API. Please ensure it is running."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders");
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> GetOrderByIdAsync(int orderId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Orders/{orderId}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to get order {OrderId}. Status: {StatusCode}", orderId, response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to retrieve order. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when getting order {OrderId}", orderId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Order API. Please ensure it is running."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order {OrderId}", orderId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> GetOrdersByUserIdAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Orders/User/{userId}");
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to get orders for user {UserId}. Status: {StatusCode}", userId, response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to retrieve orders. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when getting orders for user {UserId}", userId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Order API. Please ensure it is running."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders for user {UserId}", userId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> UpdateOrderStatusAsync(int orderId, string status)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(status),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PutAsync($"/api/Orders/{orderId}/Status", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to update order {OrderId} status. Status: {StatusCode}", orderId, response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to update order status. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when updating order {OrderId} status", orderId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Order API. Please ensure it is running."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} status", orderId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDTO?> UpdatePaymentStatusAsync(int orderId, string paymentStatus)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(paymentStatus),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PutAsync($"/api/Orders/{orderId}/PaymentStatus", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to update order {OrderId} payment status. Status: {StatusCode}", orderId, response.StatusCode);
                    return new ResponseDTO
                    {
                        IsSuccess = false,
                        Message = $"Failed to update payment status. Status: {response.StatusCode}"
                    };
                }

                return JsonSerializer.Deserialize<ResponseDTO>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error when updating order {OrderId} payment status", orderId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = "Cannot connect to Order API. Please ensure it is running."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} payment status", orderId);
                return new ResponseDTO
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
