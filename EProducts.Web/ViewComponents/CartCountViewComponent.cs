using EProducts.Web.Models;
using EProducts.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EProducts.Web.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly ICartService _cartService;
        private readonly ILogger<CartCountViewComponent> _logger;

        public CartCountViewComponent(ICartService cartService, ILogger<CartCountViewComponent> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return View(0);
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
                    return View(itemCount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart count for user {UserId}", userId);
            }

            return View(0);
        }
    }
}
