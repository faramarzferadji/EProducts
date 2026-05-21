# ShoppingCart.API Test Script
# Run this after starting ShoppingCart.API and EProducts.Api

Write-Host "`n=== ShoppingCart.API Test Suite ===" -ForegroundColor Cyan
Write-Host "Make sure both APIs are running:" -ForegroundColor Yellow
Write-Host "  - EProducts.Api: http://localhost:5097" -ForegroundColor White
Write-Host "  - ShoppingCart.API: http://localhost:5160`n" -ForegroundColor White

$baseUrl = "http://localhost:5160"
$userId = "test-user-" + (Get-Random -Maximum 9999)

# Test 1: Get non-existent cart
Write-Host "`nTest 1: Get non-existent cart for user: $userId" -ForegroundColor Green
try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/GetCart/$userId" -Method GET
    Write-Host "  Result: $($result.message)" -ForegroundColor Yellow
} catch {
    Write-Host "  Expected error: Cart not found" -ForegroundColor Gray
}

# Test 2: Add first item to cart
Write-Host "`nTest 2: Add Product 1 (qty: 2) to cart" -ForegroundColor Green
$body = @{
    cartHeader = @{
        userId = $userId
    }
    cartDetails = @(
        @{
            productId = 1
            count = 2
        }
    )
} | ConvertTo-Json

$result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/CartUpsert" -Method POST -Body $body -ContentType "application/json"
Write-Host "  Success: $($result.isSuccess)" -ForegroundColor $(if($result.isSuccess){"Green"}else{"Red"})

# Test 3: Get cart
Write-Host "`nTest 3: Retrieve cart" -ForegroundColor Green
$result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/GetCart/$userId" -Method GET
Write-Host "  Cart items: $($result.result.cartDetails.Count)" -ForegroundColor White
Write-Host "  Product ID: $($result.result.cartDetails[0].productId)" -ForegroundColor White
Write-Host "  Quantity: $($result.result.cartDetails[0].count)" -ForegroundColor White
if ($result.result.cartDetails[0].product) {
    Write-Host "  Product Name: $($result.result.cartDetails[0].product.name)" -ForegroundColor Cyan
    Write-Host "  Product Price: `$$($result.result.cartDetails[0].product.price)" -ForegroundColor Cyan
} else {
    Write-Host "  Product Details: Not loaded (check Product API connection)" -ForegroundColor Yellow
}
$cartDetailsId1 = $result.result.cartDetails[0].cartDetailsId

# Test 4: Add second product
Write-Host "`nTest 4: Add Product 2 (qty: 1) to cart" -ForegroundColor Green
$body = @{
    cartHeader = @{
        userId = $userId
    }
    cartDetails = @(
        @{
            productId = 2
            count = 1
        }
    )
} | ConvertTo-Json

$result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/CartUpsert" -Method POST -Body $body -ContentType "application/json"
Write-Host "  Success: $($result.isSuccess)" -ForegroundColor $(if($result.isSuccess){"Green"}else{"Red"})

# Test 5: Update quantity
Write-Host "`nTest 5: Add more of Product 1 (qty: +3)" -ForegroundColor Green
$body = @{
    cartHeader = @{
        userId = $userId
    }
    cartDetails = @(
        @{
            productId = 1
            count = 3
        }
    )
} | ConvertTo-Json

$result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/CartUpsert" -Method POST -Body $body -ContentType "application/json"
Write-Host "  Success: $($result.isSuccess)" -ForegroundColor $(if($result.isSuccess){"Green"}else{"Red"})

# Test 6: Get updated cart
Write-Host "`nTest 6: Retrieve updated cart" -ForegroundColor Green
$result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/GetCart/$userId" -Method GET
Write-Host "  Total cart items: $($result.result.cartDetails.Count)" -ForegroundColor White
foreach ($item in $result.result.cartDetails) {
    Write-Host "    - Product $($item.productId): Qty = $($item.count)" -ForegroundColor White
}

# Test 7: Remove one item
Write-Host "`nTest 7: Remove cart item (ID: $cartDetailsId1)" -ForegroundColor Green
try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/RemoveCart" -Method POST -Body $cartDetailsId1 -ContentType "application/json"
    Write-Host "  Success: $($result.isSuccess)" -ForegroundColor $(if($result.isSuccess){"Green"}else{"Red"})
} catch {
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 8: Final cart state
Write-Host "`nTest 8: Final cart state" -ForegroundColor Green
$result = Invoke-RestMethod -Uri "$baseUrl/api/Cart/GetCart/$userId" -Method GET
Write-Host "  Remaining items: $($result.result.cartDetails.Count)" -ForegroundColor White

Write-Host "`n=== Test Suite Complete ===" -ForegroundColor Cyan
Write-Host "Test User ID: $userId" -ForegroundColor Gray
