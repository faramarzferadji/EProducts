Write-Host "`n=== Shopping Cart Diagnostic Test ===" -ForegroundColor Cyan

# Test if APIs are running
Write-Host "`n1. Checking if APIs are running..." -ForegroundColor Yellow

$apiTests = @(
    @{ Name = "ShoppingCart.API"; Url = "http://localhost:5160/scalar/v1" },
    @{ Name = "EProducts.Api"; Url = "http://localhost:5097/scalar/v1" },
    @{ Name = "EProducts.Web"; Url = "http://localhost:5008" }
)

$allRunning = $true

foreach ($test in $apiTests) {
    try {
        $response = Invoke-WebRequest -Uri $test.Url -Method GET -TimeoutSec 2 -ErrorAction Stop
        Write-Host "  ✓ $($test.Name) is running" -ForegroundColor Green
    } catch {
        Write-Host "  ✗ $($test.Name) is NOT running" -ForegroundColor Red
        $allRunning = $false
    }
}

if (-not $allRunning) {
    Write-Host "`n⚠️  Some APIs are not running!" -ForegroundColor Red
    Write-Host "Run this to start all APIs:" -ForegroundColor Yellow
    Write-Host "  .\start-all-projects.ps1" -ForegroundColor White
    exit
}

# Check ports
Write-Host "`n2. Checking ports..." -ForegroundColor Yellow

$ports = @(5160, 5097, 5008)
foreach ($port in $ports) {
    $conn = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    if ($conn) {
        $process = Get-Process -Id $conn[0].OwningProcess -ErrorAction SilentlyContinue
        Write-Host "  ✓ Port $port is in use by $($process.ProcessName)" -ForegroundColor Green
    } else {
        Write-Host "  ✗ Port $port is NOT in use" -ForegroundColor Red
    }
}

# Instructions
Write-Host "`n3. Next Steps:" -ForegroundColor Yellow
Write-Host "  1. Open browser: http://localhost:5008" -ForegroundColor White
Write-Host "  2. Login (if not already logged in)" -ForegroundColor White
Write-Host "  3. Check diagnostics: http://localhost:5008/Cart/Diagnostics" -ForegroundColor Cyan
Write-Host "  4. Add products: http://localhost:5008/Products" -ForegroundColor White
Write-Host "  5. View cart: http://localhost:5008/Cart" -ForegroundColor White

Write-Host "`n4. Common Issues:" -ForegroundColor Yellow
Write-Host "  • Not logged in → Login first" -ForegroundColor Gray
Write-Host "  • Cart is empty → Add products first" -ForegroundColor Gray
Write-Host "  • API not running → Check step 1 above" -ForegroundColor Gray

Write-Host "`n=== Test Complete ===" -ForegroundColor Cyan

# Open diagnostics page
$openDiagnostics = Read-Host "`nOpen diagnostics page in browser? (y/n)"
if ($openDiagnostics -eq 'y') {
    Start-Process "http://localhost:5008/Cart/Diagnostics"
}
