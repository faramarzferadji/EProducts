Write-Host "=== Product Creation Diagnostic ===" -ForegroundColor Cyan

# Test 1: Check API port
Write-Host "`n1. Checking if API is running..." -ForegroundColor Yellow
$apiRunning = netstat -ano | findstr ":7152" | findstr "LISTENING"
if ($apiRunning) {
    Write-Host "   ✅ API is running on port 7152" -ForegroundColor Green
} else {
    Write-Host "   ❌ API is NOT running" -ForegroundColor Red
    Write-Host "   Start it with: cd EProducts.Api; dotnet run --launch-profile https" -ForegroundColor Yellow
}

# Test 2: Check Web port
Write-Host "`n2. Checking if Web is running..." -ForegroundColor Yellow
$webRunning = netstat -ano | findstr ":7127" | findstr "LISTENING"
if ($webRunning) {
    Write-Host "   ✅ Web is running on port 7127" -ForegroundColor Green
} else {
    Write-Host "   ❌ Web is NOT running" -ForegroundColor Red
    Write-Host "   Start it with: cd EProducts.Web; dotnet run" -ForegroundColor Yellow
}

# Test 3: Check image directory
Write-Host "`n3. Checking image upload directory..." -ForegroundColor Yellow
if (Test-Path "EProducts.Web\wwwroot\images\products") {
    Write-Host "   ✅ Image directory exists" -ForegroundColor Green
} else {
    Write-Host "   ❌ Image directory missing" -ForegroundColor Red
    Write-Host "   Creating it..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path "EProducts.Web\wwwroot\images\products" -Force | Out-Null
    Write-Host "   ✅ Created" -ForegroundColor Green
}

# Test 4: Test API connectivity
Write-Host "`n4. Testing API connectivity..." -ForegroundColor Yellow
if ($apiRunning) {
    try {
        $response = Invoke-WebRequest -Uri "https://localhost:7152/api/Products" -Method GET -SkipCertificateCheck -UseBasicParsing -TimeoutSec 5
        Write-Host "   ✅ API responding (Status: $($response.StatusCode))" -ForegroundColor Green
    } catch {
        Write-Host "   ❌ API not responding: $($_.Exception.Message)" -ForegroundColor Red
    }
} else {
    Write-Host "   ⏭️  Skipped (API not running)" -ForegroundColor Gray
}

# Test 5: Check configuration
Write-Host "`n5. Checking configuration..." -ForegroundColor Yellow
$config = Get-Content "EProducts.Web\appsettings.json" | ConvertFrom-Json
$apiUrl = $config.ServiceUrls.ProductAPI
Write-Host "   Web is configured to use: $apiUrl" -ForegroundColor White
if ($apiUrl -eq "https://localhost:7152") {
    Write-Host "   ✅ Correct API URL" -ForegroundColor Green
} else {
    Write-Host "   ❌ Wrong API URL (should be https://localhost:7152)" -ForegroundColor Red
}

Write-Host "`n=== Diagnostic Complete ===" -ForegroundColor Cyan
Write-Host "`nNext Steps:" -ForegroundColor Yellow
Write-Host "1. Make sure both API and Web are running" -ForegroundColor White
Write-Host "2. Try to create a product in browser" -ForegroundColor White
Write-Host "3. Check browser console (F12) for errors" -ForegroundColor White
Write-Host "4. Tell me what error message you see" -ForegroundColor White
