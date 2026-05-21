using EProducts.Web.Models;

namespace EProducts.Web.Services
{
    public interface IOrderService
    {
        Task<ResponseDTO?> CreateOrderAsync(OrderHeaderDto orderDto);
        Task<ResponseDTO?> GetAllOrdersAsync();
        Task<ResponseDTO?> GetOrderByIdAsync(int orderId);
        Task<ResponseDTO?> GetOrdersByUserIdAsync(string userId);
        Task<ResponseDTO?> UpdateOrderStatusAsync(int orderId, string status);
        Task<ResponseDTO?> UpdatePaymentStatusAsync(int orderId, string paymentStatus);
    }
}
