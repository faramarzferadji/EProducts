using EProducts.Web.Models;
using EProducts.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EProducts.Web.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        // GET: Orders (My Orders page)
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Please login to view your orders";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                ResponseDTO? response;

                // If user is Admin, show all orders, otherwise show only their orders
                if (userRole == "Admin")
                {
                    response = await _orderService.GetAllOrdersAsync();
                }
                else
                {
                    response = await _orderService.GetOrdersByUserIdAsync(userId);
                }

                if (response?.IsSuccess == true && response.Result != null)
                {
                    var orders = JsonSerializer.Deserialize<List<OrderHeaderDto>>(
                        response.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return View(orders ?? new List<OrderHeaderDto>());
                }

                TempData["Error"] = response?.Message ?? "Failed to retrieve orders";
                return View(new List<OrderHeaderDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading orders for user {UserId}", userId);
                TempData["Error"] = "An error occurred while loading orders";
                return View(new List<OrderHeaderDto>());
            }
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Please login to view order details";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                var response = await _orderService.GetOrderByIdAsync(id);

                if (response?.IsSuccess == true && response.Result != null)
                {
                    var order = JsonSerializer.Deserialize<OrderHeaderDto>(
                        response.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (order != null)
                    {
                        // Check if user has permission to view this order
                        if (userRole != "Admin" && order.UserId != userId)
                        {
                            TempData["Error"] = "You don't have permission to view this order";
                            return RedirectToAction(nameof(Index));
                        }

                        return View(order);
                    }
                }

                TempData["Error"] = response?.Message ?? "Order not found";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading order {OrderId}", id);
                TempData["Error"] = "An error occurred while loading order details";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Orders/CompletePayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompletePayment(int orderId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Please login to complete payment";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                // First, verify the order belongs to the user
                var orderResponse = await _orderService.GetOrderByIdAsync(orderId);

                if (orderResponse?.IsSuccess == true && orderResponse.Result != null)
                {
                    var order = JsonSerializer.Deserialize<OrderHeaderDto>(
                        orderResponse.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (order != null && (order.UserId == userId || userRole == "Admin"))
                    {
                        // Update payment status
                        var response = await _orderService.UpdatePaymentStatusAsync(orderId, "Completed");

                        if (response?.IsSuccess == true)
                        {
                            TempData["Success"] = "Payment marked as completed successfully!";
                            _logger.LogInformation("Payment completed for order {OrderId} by user {UserId}", orderId, userId);
                        }
                        else
                        {
                            TempData["Error"] = response?.Message ?? "Failed to update payment status";
                        }
                    }
                    else
                    {
                        TempData["Error"] = "You don't have permission to complete payment for this order";
                    }
                }
                else
                {
                    TempData["Error"] = "Order not found";
                }

                return RedirectToAction(nameof(Details), new { id = orderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completing payment for order {OrderId}", orderId);
                TempData["Error"] = "An error occurred while completing payment";
                return RedirectToAction(nameof(Details), new { id = orderId });
            }
        }

        // POST: Orders/CancelOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Please login to cancel order";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                // First, verify the order belongs to the user
                var orderResponse = await _orderService.GetOrderByIdAsync(orderId);

                if (orderResponse?.IsSuccess == true && orderResponse.Result != null)
                {
                    var order = JsonSerializer.Deserialize<OrderHeaderDto>(
                        orderResponse.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (order != null && (order.UserId == userId || userRole == "Admin"))
                    {
                        // Update order status to Cancelled
                        var response = await _orderService.UpdateOrderStatusAsync(orderId, "Cancelled");

                        if (response?.IsSuccess == true)
                        {
                            TempData["Success"] = "Order cancelled successfully";
                            _logger.LogInformation("Order {OrderId} cancelled by user {UserId}", orderId, userId);
                        }
                        else
                        {
                            TempData["Error"] = response?.Message ?? "Failed to cancel order";
                        }
                    }
                    else
                    {
                        TempData["Error"] = "You don't have permission to cancel this order";
                    }
                }
                else
                {
                    TempData["Error"] = "Order not found";
                }

                return RedirectToAction(nameof(Details), new { id = orderId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling order {OrderId}", orderId);
                TempData["Error"] = "An error occurred while cancelling order";
                return RedirectToAction(nameof(Details), new { id = orderId });
            }
        }
    }
}
