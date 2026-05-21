# Port Cleanup and Process Management Script

Write-Host "=== EProducts Port and Process Management ===" -ForegroundColor Cyan
Write-Host ""

# Function to kill processes on a specific port
function Stop-ProcessOnPort {
    param(
        [int]$Port
    )

    Write-Host "Checking port $Port..." -ForegroundColor Yellow

    # Get process IDs listening on the port
    $listeners = netstat -ano | Select-String ":$Port\s" | Select-String "LISTENING"

    if ($listeners) {
        Write-Host "Found processes using port $Port" -ForegroundColor Yellow

        foreach ($line in $listeners) {
            $parts = $line -split '\s+' | Where-Object { $_ -ne '' }
            $pid = $parts[-1]

            if ($pid -match '^\d+$') {
                try {
                    $process = Get-Process -Id $pid -ErrorAction SilentlyContinue
                    if ($process) {
                        Write-Host "  Stopping process: $($process.ProcessName) (PID: $pid)" -ForegroundColor Red
                        Stop-Process -Id $pid -Force
                        Write-Host "  Process stopped successfully" -ForegroundColor Green
                    }
                } catch {
                    Write-Host "  Could not stop process $pid : $($_.Exception.Message)" -ForegroundColor Red
                }
            }
        }
    } else {
        Write-Host "  No processes listening on port $Port" -ForegroundColor Green
    }

    # Check for TIME_WAIT connections
    $timeWaits = netstat -ano | Select-String ":$Port\s" | Select-String "TIME_WAIT"
    if ($timeWaits) {
        Write-Host "  Found $($timeWaits.Count) TIME_WAIT connection(s) (will clear automatically)" -ForegroundColor Gray
    }
}

# Stop API processes (port 7152, 5097)
Write-Host "1. Checking EProducts.Api ports..." -ForegroundColor Cyan
Stop-ProcessOnPort -Port 7152
Stop-ProcessOnPort -Port 5097

Write-Host ""
Write-Host "2. Checking EProducts.Web ports..." -ForegroundColor Cyan
Stop-ProcessOnPort -Port 7127
Stop-ProcessOnPort -Port 5008

Write-Host ""
Write-Host "3. Checking for orphaned dotnet processes..." -ForegroundColor Cyan
$dotnetProcesses = Get-Process -Name dotnet -ErrorAction SilentlyContinue
if ($dotnetProcesses) {
    Write-Host "  Found $($dotnetProcesses.Count) dotnet process(es)" -ForegroundColor Yellow

    foreach ($proc in $dotnetProcesses) {
        try {
            $cmdLine = (Get-CimInstance Win32_Process -Filter "ProcessId = $($proc.Id)").CommandLine

            if ($cmdLine -like "*EProducts*") {
                Write-Host "  Found EProducts process (PID: $($proc.Id))" -ForegroundColor Yellow
                Write-Host "    Command: $cmdLine" -ForegroundColor Gray

                $confirm = Read-Host "    Stop this process? (y/n)"
                if ($confirm -eq 'y') {
                    Stop-Process -Id $proc.Id -Force
                    Write-Host "    Process stopped" -ForegroundColor Green
                }
            }
        } catch {
            Write-Host "  Could not get details for PID: $($proc.Id)" -ForegroundColor Gray
        }
    }
} else {
    Write-Host "  No dotnet processes found" -ForegroundColor Green
}

Write-Host ""
Write-Host "=== Cleanup Complete ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "You can now start the applications:" -ForegroundColor Green
Write-Host "  cd EProducts.Api; dotnet run --launch-profile https" -ForegroundColor White
Write-Host "  cd EProducts.Web; dotnet run" -ForegroundColor White
Write-Host ""
