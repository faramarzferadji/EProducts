# Stop All EProducts APIs
# This script stops all running instances of the EProducts APIs

Write-Host "Stopping all EProducts API instances..." -ForegroundColor Cyan

# Find and stop processes using common ports
$ports = @(5097, 7152, 5160, 7050, 5008, 7127)

foreach ($port in $ports) {
    $connections = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue

    if ($connections) {
        foreach ($conn in $connections) {
            $processId = $conn.OwningProcess
            $process = Get-Process -Id $processId -ErrorAction SilentlyContinue

            if ($process) {
                Write-Host "  Stopping $($process.ProcessName) (PID: $processId) on port $port" -ForegroundColor Yellow
                Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
                Write-Host "    Stopped ✓" -ForegroundColor Green
            }
        }
    }
}

# Also stop by process name
$processNames = @("EProducts.Api", "ShoppingCart.API", "EProducts.Web")

foreach ($processName in $processNames) {
    $processes = Get-Process -Name $processName -ErrorAction SilentlyContinue

    if ($processes) {
        foreach ($process in $processes) {
            Write-Host "  Stopping $processName (PID: $($process.Id))" -ForegroundColor Yellow
            Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
            Write-Host "    Stopped ✓" -ForegroundColor Green
        }
    }
}

Write-Host "`nAll API instances stopped!" -ForegroundColor Green
Write-Host "You can now start fresh instances.`n" -ForegroundColor Gray
