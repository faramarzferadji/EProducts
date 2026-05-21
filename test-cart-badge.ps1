# Cart Badge Test Script

Write-Host "`n=== Shopping Cart Badge Test ===" -ForegroundColor Cyan

# Check if web app is running
Write-Host "`n1. Checking if EProducts.Web is running..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5008" -Method GET -TimeoutSec 2 -ErrorAction Stop
    Write-Host "  ✓ EProducts.Web is running" -ForegroundColor Green
} catch {
    Write-Host "  ✗ EProducts.Web is NOT running" -ForegroundColor Red
    Write-Host "  Start it with: cd EProducts.Web; dotnet run" -ForegroundColor Yellow
    exit
}

# Check if ShoppingCart.API is running
Write-Host "`n2. Checking if ShoppingCart.API is running..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5160/scalar/v1" -Method GET -TimeoutSec 2 -ErrorAction Stop
    Write-Host "  ✓ ShoppingCart.API is running" -ForegroundColor Green
} catch {
    Write-Host "  ✗ ShoppingCart.API is NOT running" -ForegroundColor Red
    Write-Host "  Start it with: cd ShoppingCart.API; dotnet run" -ForegroundColor Yellow
    exit
}

Write-Host "`n3. Test Instructions:" -ForegroundColor Yellow
Write-Host "  
  To test the cart badge:

  1. Open browser: http://localhost:5008

  2. Login with your credentials

  3. Check the navbar - you should see a cart icon with a badge
     - Badge shows '0' (gray) if cart is empty
     - Badge shows count (red) if cart has items

  4. Add a product to cart:
     - Go to Products page
     - Click on a product
     - Select quantity (e.g., 2)
     - Click 'Add to Cart'

  5. Navigate to any page (Home, Products, etc.)
     - Badge should update to show '2' (or your quantity)

  6. Add another product with quantity 3
     - Badge should show '5' (2 + 3)

  7. Go to Cart page
     - Verify items are there
     - Remove an item or change quantity

  8. Navigate away and come back
     - Badge should reflect new count

  Test the AJAX endpoint:
  - Navigate to: http://localhost:5008/Cart/GetCartCount
  - Should return JSON: { 'count': X }

" -ForegroundColor White

Write-Host "4. Quick Cart Count Check:" -ForegroundColor Yellow
Write-Host "  NOTE: You must be logged in for this to work!" -ForegroundColor Red

$openBrowser = Read-Host "`nOpen test page in browser? (y/n)"
if ($openBrowser -eq 'y') {
    Write-Host "  Opening http://localhost:5008..." -ForegroundColor Cyan
    Start-Process "http://localhost:5008"
    Start-Sleep -Seconds 2
    Write-Host "  Opening Cart diagnostics..." -ForegroundColor Cyan
    Start-Process "http://localhost:5008/Cart/Diagnostics"
}

Write-Host "`n=== Test Complete ===" -ForegroundColor Cyan
Write-Host "Look for the cart icon (🛒) in the navbar with a badge showing item count!" -ForegroundColor Green
