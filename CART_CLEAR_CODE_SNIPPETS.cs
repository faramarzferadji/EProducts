// ============================================================
// CART CLEAR AFTER CHECKOUT - CODE SNIPPETS
// Copy and paste these into your existing files
// ============================================================

// ============================================================
// FILE 1: EProducts.Web/Services/CartService.cs
// ACTION: Add this method to your CartService class
// ============================================================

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

// ============================================================
// FILE 2: ShoppingCart.API/Controllers/CartController.cs
// ACTION: Add this endpoint method to your CartController
// ============================================================

// DELETE: api/Cart/Clear/{userId}
[HttpDelete("Clear/{userId}")]
public async Task<ActionResult<ResponseDto>> ClearCart(string userId)
{
    try
    {
        _logger.LogInformation("Attempting to clear cart for user: {UserId}", userId);

        var cartHeader = await _context.CartHeaders
            .Include(c => c.CartDetails)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cartHeader == null)
        {
            _logger.LogInformation("No cart found for user {UserId}", userId);
            return Ok(new ResponseDto
            {
                IsSuccess = true,
                Message = "Cart is already empty"
            });
        }

        // Remove all cart details first
        if (cartHeader.CartDetails != null && cartHeader.CartDetails.Any())
        {
            _context.CartDetails.RemoveRange(cartHeader.CartDetails);
            _logger.LogInformation("Removed {Count} items from cart for user {UserId}", 
                cartHeader.CartDetails.Count, userId);
        }

        // Remove cart header
        _context.CartHeaders.Remove(cartHeader);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Cart cleared successfully for user: {UserId}", userId);

        return Ok(new ResponseDto
        {
            IsSuccess = true,
            Message = "Cart cleared successfully"
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error clearing cart for user {UserId}", userId);
        return StatusCode(500, new ResponseDto
        {
            IsSuccess = false,
            Message = $"Error clearing cart: {ex.Message}"
        });
    }
}

// ============================================================
// REQUIRED USING STATEMENTS
// ============================================================

// For CartService.cs (EProducts.Web):
using System.Text;
using System.Text.Json;

// For CartController.cs (ShoppingCart.API):
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

// ============================================================
// TESTING COMMANDS
// ============================================================

/*
Test the Clear Cart endpoint directly:

PowerShell:
Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/Clear/YOUR_USER_ID" -Method Delete

cURL:
curl -X DELETE http://localhost:5160/api/Cart/Clear/YOUR_USER_ID

Expected Response:
{
  "isSuccess": true,
  "result": null,
  "message": "Cart cleared successfully"
}
*/

// ============================================================
// IMPLEMENTATION CHECKLIST
// ============================================================

/*
✓ Step 1: ICartService.cs - Add ClearCartAsync method signature [DONE]
✓ Step 2: CartService.cs - Add ClearCartAsync implementation [TODO - Add code above]
✓ Step 3: CartController.cs (API) - Add Clear endpoint [TODO - Add code above]
✓ Step 4: CartController.cs (Web) - Call ClearCartAsync after order [DONE]
✓ Step 5: Rebuild both projects
✓ Step 6: Restart applications
✓ Step 7: Test the flow
*/
