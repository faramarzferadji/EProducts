# Test CartUpsert Fix
# This script tests the corrected CartUpsert endpoint

$baseUrl = "http://localhost:5160"

Write-Host "`n=== Testing CartUpsert Fix ===" -ForegroundColor Cyan
Write-Host "Make sure ShoppingCart.API is running on $baseUrl`n" -ForegroundColor Yellow

# Test with CORRECT format (no product object)
Write-Host "Test 1: Add item with CORRECT format" -ForegroundColor Green

$correctBody = @{
    cartHeader = @{
        userId = "fix-test-user"
        couponCode = ""
    }
    cartDetails = @(
        @{
            productId = 1
            count = 2
        }
    )
} | ConvertTo-Json -Depth 3

Write-Host "Request Body:" -ForegroundColor Gray
Write-Host $correctBody -ForegroundColor White

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/CartUpsert" `
        -Method POST `
        -Body $correctBody `
        -ContentType "application/json"

    Write-Host "`n✅ SUCCESS!" -ForegroundColor Green
    Write-Host "Response: $($result | ConvertTo-Json -Depth 5)" -ForegroundColor Cyan
}
catch {
    Write-Host "`n❌ FAILED!" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Yellow

    # Try to parse error details
    if ($_.ErrorDetails.Message) {
        $errorJson = $_.ErrorDetails.Message | ConvertFrom-Json
        Write-Host "`nError Details:" -ForegroundColor Red
        Write-Host ($errorJson | ConvertTo-Json -Depth 5) -ForegroundColor Yellow
    }
}

# Get the cart to verify
Write-Host "`nTest 2: Get cart to verify product details are populated" -ForegroundColor Green

try {
    $cart = Invoke-RestMethod -Uri "$baseUrl/api/Cart/GetCart/fix-test-user" -Method GET

    Write-Host "✅ Cart retrieved successfully!" -ForegroundColor Green
    Write-Host "Items in cart: $($cart.result.cartDetails.Count)" -ForegroundColor White

    if ($cart.result.cartDetails[0].product) {
        Write-Host "✅ Product details populated:" -ForegroundColor Green
        Write-Host "  Product Name: $($cart.result.cartDetails[0].product.name)" -ForegroundColor Cyan
        Write-Host "  Product Price: `$$($cart.result.cartDetails[0].product.price)" -ForegroundColor Cyan
    }
    else {
        Write-Host "⚠️  Product details not populated (EProducts.Api may not be running)" -ForegroundColor Yellow
    }
}
catch {
    Write-Host "❌ Failed to get cart" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host "`n=== Test Complete ===" -ForegroundColor Cyan
