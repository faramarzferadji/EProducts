# Product Creation Diagnostic Script

Write-Host "=== EProducts.Web - Product Creation Diagnostics ===" -ForegroundColor Cyan
Write-Host ""

# Check 1: Verify API URL configuration
Write-Host "1. Checking API URL Configuration..." -ForegroundColor Yellow
$appsettings = Get-Content "EProducts.Web\appsettings.json" | ConvertFrom-Json
$productApiUrl = $appsettings.ServiceUrls.ProductAPI
Write-Host "   Configured Product API URL: $productApiUrl" -ForegroundColor Green

# Check 2: Test API connectivity
Write-Host ""
Write-Host "2. Testing API Connectivity..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$productApiUrl/api/Products" -Method GET -UseBasicParsing -TimeoutSec 5
    Write-Host "   API Status: Connected (Status Code: $($response.StatusCode))" -ForegroundColor Green
} catch {
    Write-Host "   API Status: NOT REACHABLE" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "   SOLUTION: Make sure EProducts.Api is running with:" -ForegroundColor Yellow
    Write-Host "   cd EProducts.Api" -ForegroundColor White
    Write-Host "   dotnet run --launch-profile https" -ForegroundColor White
}

# Check 3: Verify image upload directory
Write-Host ""
Write-Host "3. Checking Image Upload Directory..." -ForegroundColor Yellow
$imageDir = "EProducts.Web\wwwroot\images\products"
if (Test-Path $imageDir) {
    Write-Host "   Image directory exists: $imageDir" -ForegroundColor Green
    $permissions = (Get-Acl $imageDir).Access | Where-Object {$_.FileSystemRights -match "Write"}
    if ($permissions) {
        Write-Host "   Directory is writable" -ForegroundColor Green
    } else {
        Write-Host "   WARNING: Directory may not be writable" -ForegroundColor Red
    }
} else {
    Write-Host "   Image directory does NOT exist" -ForegroundColor Red
    Write-Host "   Creating directory..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path $imageDir -Force | Out-Null
    Write-Host "   Directory created successfully" -ForegroundColor Green
}

# Check 4: Verify ProductDto model
Write-Host ""
Write-Host "4. Checking ProductDto Model..." -ForegroundColor Yellow
$productDtoWeb = Get-Content "EProducts.Web\Models\ProductDto.cs" -Raw
$productDtoApi = Get-Content "EProducts.Api\Models\Dto\ProductDto.cs" -Raw

if ($productDtoWeb -and $productDtoApi) {
    Write-Host "   ProductDto models found in both projects" -ForegroundColor Green
} else {
    Write-Host "   ERROR: ProductDto models not found" -ForegroundColor Red
}

Write-Host ""
Write-Host "=== Diagnostic Complete ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "To start the API with HTTPS:" -ForegroundColor Yellow
Write-Host "cd EProducts.Api" -ForegroundColor White
Write-Host "dotnet run --launch-profile https" -ForegroundColor White
Write-Host ""
Write-Host "To start the Web application:" -ForegroundColor Yellow
Write-Host "cd EProducts.Web" -ForegroundColor White
Write-Host "dotnet run" -ForegroundColor White
