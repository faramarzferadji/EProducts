# Quick Test Script
# Run this to verify the API is working

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " EProducts API - Quick Test" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Test 1: Check if API is running
Write-Host "Test 1: Checking if API is running..." -ForegroundColor Yellow
try {
    $health = Invoke-WebRequest -Uri "https://localhost:7151/api/Products" -SkipCertificateCheck -Method Get -TimeoutSec 5
    Write-Host "✅ API is running!" -ForegroundColor Green
    Write-Host "   Status: $($health.StatusCode)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ API is NOT running!" -ForegroundColor Red
    Write-Host "   Please start the API first:" -ForegroundColor Yellow
    Write-Host "   cd EProducts.Api" -ForegroundColor White
    Write-Host "   dotnet run --launch-profile https" -ForegroundColor White
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit
}

Write-Host ""

# Test 2: Create a test product
Write-Host "Test 2: Creating a test product..." -ForegroundColor Yellow

$productData = @{
    name = "QuickTest Product $(Get-Date -Format 'HHmmss')"
    price = 19.99
    description = "Created by quick test script"
    imageUrl = ""
} | ConvertTo-Json

try {
    $response = Invoke-WebRequest `
        -Uri "https://localhost:7151/api/Products" `
        -Method POST `
        -Body $productData `
        -ContentType "application/json" `
        -SkipCertificateCheck

    if ($response.StatusCode -eq 201) {
        Write-Host "✅ Product created successfully!" -ForegroundColor Green
        $result = $response.Content | ConvertFrom-Json
        Write-Host "   Product ID: $($result.result.productId)" -ForegroundColor Cyan
        Write-Host "   Name: $($result.result.name)" -ForegroundColor Cyan
        Write-Host "   Price: `$$($result.result.price)" -ForegroundColor Cyan
    }
} catch {
    Write-Host "❌ Failed to create product!" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Yellow

    if ($_.Exception.Response) {
        $reader = [System.IO.StreamReader]::new($_.Exception.Response.GetResponseStream())
        $errorBody = $reader.ReadToEnd()
        Write-Host "   Response: $errorBody" -ForegroundColor Yellow
    }
}

Write-Host ""

# Test 3: List all products
Write-Host "Test 3: Listing all products..." -ForegroundColor Yellow
try {
    $listResponse = Invoke-WebRequest -Uri "https://localhost:7151/api/Products" -SkipCertificateCheck
    $products = ($listResponse.Content | ConvertFrom-Json).result

    Write-Host "✅ Found $($products.Count) product(s)" -ForegroundColor Green

    if ($products.Count -gt 0) {
        Write-Host ""
        Write-Host "Recent products:" -ForegroundColor Cyan
        $products | Select-Object -Last 5 | ForEach-Object {
            Write-Host "   - $($_.productId): $($_.name) - `$$($_.price)" -ForegroundColor White
        }
    }
} catch {
    Write-Host "❌ Failed to list products!" -ForegroundColor Red
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Test Complete!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. If all tests passed, the API is working correctly" -ForegroundColor White
Write-Host "2. Start the Web app and try creating a product from the UI" -ForegroundColor White
Write-Host "3. Check Web console logs for any errors" -ForegroundColor White
Write-Host "4. Use Diagnostics page (/Diagnostics) to check health" -ForegroundColor White
Write-Host ""
Read-Host "Press Enter to exit"
