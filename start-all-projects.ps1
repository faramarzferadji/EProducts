# Run all EProducts projects simultaneously

Write-Host "Starting EProducts Solution..." -ForegroundColor Green

# Stop any existing instances first
Write-Host "`nChecking for existing instances..." -ForegroundColor Yellow
$ports = @(5097, 5160, 5008)
foreach ($port in $ports) {
    $connections = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    if ($connections) {
        foreach ($conn in $connections) {
            $processId = $conn.OwningProcess
            $process = Get-Process -Id $processId -ErrorAction SilentlyContinue
            if ($process) {
                Write-Host "  Stopping existing process on port $port (PID: $processId)" -ForegroundColor Yellow
                Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
            }
        }
    }
}
Start-Sleep -Seconds 1

# Start EProducts.Api
Write-Host "`nStarting EProducts.Api on http://localhost:5097..." -ForegroundColor Cyan
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\EProducts.Api'; dotnet run"

# Wait a bit before starting next project
Start-Sleep -Seconds 3

# Start ShoppingCart.API
Write-Host "Starting ShoppingCart.API on http://localhost:5160..." -ForegroundColor Cyan
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\ShoppingCart.API'; dotnet run"

# Wait a bit before starting next project
Start-Sleep -Seconds 3

# Start EProducts.Web
Write-Host "Starting EProducts.Web on http://localhost:5008..." -ForegroundColor Cyan
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\EProducts.Web'; dotnet run"

Write-Host "`n✅ All projects started!" -ForegroundColor Green
Write-Host "`nProject URLs:" -ForegroundColor Yellow
Write-Host "  - EProducts.Api: http://localhost:5097/scalar/v1" -ForegroundColor White
Write-Host "  - ShoppingCart.API: http://localhost:5160/scalar/v1" -ForegroundColor White
Write-Host "  - EProducts.Web: http://localhost:5008" -ForegroundColor White
Write-Host "`nPress Ctrl+C in each terminal window to stop the projects." -ForegroundColor Gray
Write-Host "Or run: .\stop-all-apis.ps1 to stop all at once.`n" -ForegroundColor Gray
