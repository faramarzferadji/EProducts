using EProducts.Web.Models;
using EProducts.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EProducts.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly ILogger<CartController> _logger;

        public CartController(ICartService cartService, IOrderService orderService, ILogger<CartController> logger)
        {
            _cartService = cartService;
            _orderService = orderService;
            _logger = logger;
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetString("UserId");

            _logger.LogInformation("Cart Index accessed. UserId from session: {UserId}", userId ?? "NULL");

            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("No UserId in session, redirecting to login");
                TempData["Error"] = "Please login to view your cart";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                _logger.LogInformation("Calling CartService.GetCartByUserIdAsync for user: {UserId}", userId);
                var response = await _cartService.GetCartByUserIdAsync(userId);

                _logger.LogInformation("CartService response - IsSuccess: {IsSuccess}, Result null: {ResultNull}", 
                    response?.IsSuccess ?? false, response?.Result == null);

                if (response?.IsSuccess == true && response.Result != null)
                {
                    var cart = JsonSerializer.Deserialize<CartDto>(
                        response.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    _logger.LogInformation("Cart deserialized successfully. Cart details count: {Count}", 
                        cart?.CartDetails?.Count() ?? 0);

                    return View(cart);
                }

                _logger.LogWarning("No cart found or API returned error. Message: {Message}", response?.Message ?? "No message");

                // Return empty cart if no cart exists
                var emptyCart = new CartDto { CartHeader = new CartHeaderDto { UserId = userId } };
                return View(emptyCart);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in Cart Index for user {UserId}", userId);
                TempData["Error"] = $"Error loading cart: {ex.Message}";
                return View(new CartDto { CartHeader = new CartHeaderDto { UserId = userId } });
            }
        }

        // POST: Cart/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, string productName, double productPrice, string? productImageUrl, int quantity = 1)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Please login to add items to cart";
                return RedirectToAction("Login", "Auth");
            }

            var cartDto = new CartDto
            {
                CartHeader = new CartHeaderDto
                {
                    UserId = userId
                },
                CartDetails = new List<CartDetailsDto>
                {
                    new CartDetailsDto
                    {
                        ProductId = productId,
                        Count = quantity
                    }
                }
            };

            var response = await _cartService.UpsertCartAsync(cartDto);

            if (response?.IsSuccess == true)
            {
                TempData["Success"] = $"Added {productName} to cart successfully!";
                return RedirectToAction("Index", "Products");
            }

            TempData["Error"] = response?.Message ?? "Failed to add item to cart";
            return RedirectToAction("Details", "Products", new { id = productId });
        }

        // POST: Cart/RemoveFromCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromCart(int cartDetailsId)
        {
            var response = await _cartService.RemoveFromCartAsync(cartDetailsId);

            if (response?.IsSuccess == true)
            {
                TempData["Success"] = "Item removed from cart";
            }
            else
            {
                TempData["Error"] = response?.Message ?? "Failed to remove item";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int productId, int newQuantity)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "User not logged in" });
            }

            if (newQuantity <= 0)
            {
                return Json(new { success = false, message = "Quantity must be greater than 0" });
            }

            var cartDto = new CartDto
            {
                CartHeader = new CartHeaderDto
                {
                    UserId = userId
                },
                CartDetails = new List<CartDetailsDto>
                {
                    new CartDetailsDto
                    {
                        ProductId = productId,
                        Count = newQuantity
                    }
                }
            };

            var response = await _cartService.UpsertCartAsync(cartDto);

            if (response?.IsSuccess == true)
            {
                return Json(new { success = true, message = "Quantity updated" });
            }

            return Json(new { success = false, message = response?.Message ?? "Failed to update quantity" });
        }

        // GET: Cart/Diagnostics - For troubleshooting
        public async Task<IActionResult> Diagnostics()
        {
            var diagnostics = new
            {
                UserId = HttpContext.Session.GetString("UserId"),
                UserEmail = HttpContext.Session.GetString("UserEmail"),
                UserName = HttpContext.Session.GetString("UserName"),
                SessionAvailable = HttpContext.Session.IsAvailable,
                SessionId = HttpContext.Session.Id
            };

            if (!string.IsNullOrEmpty(diagnostics.UserId))
            {
                try
                {
                    var response = await _cartService.GetCartByUserIdAsync(diagnostics.UserId);
                    ViewBag.ApiResponse = response;
                    ViewBag.ApiResponseJson = JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true });
                }
                catch (Exception ex)
                {
                    ViewBag.ApiError = ex.Message;
                    ViewBag.ApiStackTrace = ex.StackTrace;
                }
            }

            return View(diagnostics);
        }

        // GET: Cart/GetCartCount - AJAX endpoint for getting cart count
        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { count = 0 });
            }

            try
            {
                var response = await _cartService.GetCartByUserIdAsync(userId);

                if (response?.IsSuccess == true && response.Result != null)
                {
                    var cart = JsonSerializer.Deserialize<CartDto>(
                        response.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var itemCount = cart?.CartDetails?.Sum(x => x.Count) ?? 0;
                    return Json(new { count = itemCount });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart count for user {UserId}", userId);
            }

            return Json(new { count = 0 });
        }

        // GET: Cart/Checkout
        public async Task<IActionResult> Checkout()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Please login to proceed with checkout";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                // Get cart data
                var response = await _cartService.GetCartByUserIdAsync(userId);

                if (response?.IsSuccess != true || response.Result == null)
                {
                    TempData["Error"] = "Unable to retrieve cart. Please try again.";
                    return RedirectToAction(nameof(Index));
                }

                var cart = JsonSerializer.Deserialize<CartDto>(
                    response.Result.ToString()!,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (cart?.CartDetails == null || !cart.CartDetails.Any())
                {
                    TempData["Error"] = "Your cart is empty. Please add items before checkout.";
                    return RedirectToAction(nameof(Index));
                }

                // Calculate totals
                var subtotal = cart.CartDetails.Sum(x => (x.Product?.Price ?? 0) * x.Count);
                var shippingCost = 0.0; // Free shipping
                var tax = subtotal * 0.10; // 10% tax
                var total = subtotal + shippingCost + tax;

                // Create checkout DTO
                var checkoutDto = new CheckoutDto
                {
                    UserId = userId,
                    UserName = userName ?? "",
                    UserEmail = userEmail ?? "",
                    Cart = cart,
                    Subtotal = subtotal,
                    ShippingCost = shippingCost,
                    Tax = tax,
                    Total = total,
                    FullName = userName ?? "",
                    Country = "United States" // Default country
                };

                return View(checkoutDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading checkout page for user {UserId}", userId);
                TempData["Error"] = "An error occurred while loading checkout. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutDto checkoutDto)
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Please login to proceed with checkout";
                return RedirectToAction("Login", "Auth");
            }

            // Validate required fields
            if (string.IsNullOrEmpty(checkoutDto.FullName) ||
                string.IsNullOrEmpty(checkoutDto.Phone) ||
                string.IsNullOrEmpty(checkoutDto.AddressLine1) ||
                string.IsNullOrEmpty(checkoutDto.City) ||
                string.IsNullOrEmpty(checkoutDto.State) ||
                string.IsNullOrEmpty(checkoutDto.ZipCode))
            {
                TempData["Error"] = "Please fill in all required delivery information fields.";

                // Reload cart data
                var response = await _cartService.GetCartByUserIdAsync(userId);
                if (response?.IsSuccess == true && response.Result != null)
                {
                    checkoutDto.Cart = JsonSerializer.Deserialize<CartDto>(
                        response.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return View(checkoutDto);
            }

            try
            {
                // Get cart data to create order
                var cartResponse = await _cartService.GetCartByUserIdAsync(userId);

                if (cartResponse?.IsSuccess != true || cartResponse.Result == null)
                {
                    TempData["Error"] = "Unable to retrieve cart data. Please try again.";
                    return View(checkoutDto);
                }

                var cart = JsonSerializer.Deserialize<CartDto>(
                    cartResponse.Result.ToString()!,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (cart?.CartDetails == null || !cart.CartDetails.Any())
                {
                    TempData["Error"] = "Your cart is empty.";
                    return RedirectToAction(nameof(Index));
                }

                // Create order in Order.Api
                var orderHeader = new OrderHeaderDto
                {
                    UserId = userId,
                    UserName = HttpContext.Session.GetString("UserName") ?? "",
                    UserEmail = HttpContext.Session.GetString("UserEmail") ?? "",
                    OrderTotal = cart.CartDetails.Sum(item => (item.Product?.Price ?? 0) * item.Count),
                    PaymentMethod = "Cash", // or whatever method the user selected
                    // ...other properties...
                    OrderDetails = cart.CartDetails?.Select(cd => new OrderDetailsDto
                    {
                        ProductId = cd.ProductId,
                        ProductName = cd.Product?.Name ?? string.Empty,
                        ProductDescription = cd.Product?.Description ?? string.Empty,
                        ProductImageUrl = cd.Product?.ImageUrl ?? string.Empty,
                        ProductPrice = cd.Product?.Price ?? 0,
                        Quantity = cd.Count,
                        TotalPrice = (cd.Product?.Price ?? 0) * cd.Count
                    }).ToList()
                };

                // Set initial status
                if (orderHeader.PaymentMethod == "Cash")
                {
                    orderHeader.PaymentStatus = "Completed";
                    orderHeader.OrderStatus = "Processing";
                    orderHeader.PaymentDate = DateTime.UtcNow;
                }
                else
                {
                    orderHeader.OrderStatus = "Pending";
                    orderHeader.PaymentStatus = "Pending";
                }
                orderHeader.OrderDate = DateTime.UtcNow;

                var orderResponse = await _orderService.CreateOrderAsync(orderHeader);

                if (orderResponse?.IsSuccess == true)
                {
                    var createdOrder = JsonSerializer.Deserialize<OrderHeaderDto>(
                        orderResponse.Result?.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    _logger.LogInformation("Order created successfully: Order #{OrderId} for user {UserId}", 
                        createdOrder?.OrderHeaderId, userId);

                    // Clear the cart after successful order

                    try
                    {
                        foreach (var item in cart.CartDetails)
                        {
                            await _cartService.RemoveFromCartAsync(item.CartDetailsId);
                        }
                        // Clear the cart count in session
                        HttpContext.Session.SetInt32("CartCount", 0);
                        _logger.LogInformation("Cart cleared for user {UserId} after order #{OrderId}", userId, createdOrder?.OrderHeaderId);
                    }
                    catch (Exception clearEx)
                    {
                        _logger.LogWarning(clearEx, "Failed to clear cart for user {UserId} after order, but order was created successfully", userId);
                        // Don't fail the order if cart clearing fails
                    }

                    TempData["Success"] = $"Order placed successfully! Order #{createdOrder?.OrderHeaderId}. Total: {createdOrder?.OrderTotal:C}";

                    return RedirectToAction("Index", "Orders");
                }
                else
                {
                    _logger.LogError("Failed to create order: {Message}", orderResponse?.Message);
                    TempData["Error"] = orderResponse?.Message ?? "Failed to create order. Please try again.";

                    // Reload cart data
                    checkoutDto.Cart = cart;
                    return View(checkoutDto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing checkout for user {UserId}", userId);
                TempData["Error"] = "An error occurred while processing your order. Please try again.";

                // Reload cart data
                var response = await _cartService.GetCartByUserIdAsync(userId);
                if (response?.IsSuccess == true && response.Result != null)
                {
                    checkoutDto.Cart = JsonSerializer.Deserialize<CartDto>(
                        response.Result.ToString()!,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                return View(checkoutDto);
            }
        }
    }
}

