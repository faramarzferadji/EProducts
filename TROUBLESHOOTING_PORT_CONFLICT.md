# Port Already in Use - Troubleshooting Guide

## Error Message
```
System.IO.IOException: Failed to bind to address https://127.0.0.1:7152: address already in use.
```

## Cause
This error occurs when another process is already using port 7152 (or any other port your application needs).

## Quick Fix

### Option 1: Use the Cleanup Script (Recommended)
```powershell
# Run from solution root
.\cleanup-ports.ps1
```

This script will:
- ✅ Find and stop processes using EProducts ports (7152, 5097, 7127, 5008)
- ✅ Show you any TIME_WAIT connections (they clear automatically)
- ✅ Help you identify orphaned dotnet processes

### Option 2: Manual Cleanup

#### Step 1: Find the Process Using the Port
```powershell
# Find what's using port 7152
netstat -ano | findstr :7152
```

Look for lines with `LISTENING` status. The last number is the Process ID (PID).

Example output:
```
TCP    0.0.0.0:7152           0.0.0.0:0              LISTENING       12345
                                                                      ^^^^^ This is the PID
```

#### Step 2: Identify the Process
```powershell
# Get process details by PID
Get-Process -Id 12345
```

#### Step 3: Stop the Process
```powershell
# Stop the process
Stop-Process -Id 12345 -Force
```

#### Step 4: Alternative - Kill All Dotnet Processes
```powershell
# CAUTION: This stops ALL dotnet processes
Get-Process -Name dotnet | Stop-Process -Force
```

### Option 3: Stop Only EProducts Processes
```powershell
Get-Process -Name dotnet -ErrorAction SilentlyContinue | 
    Where-Object {
        (Get-CimInstance Win32_Process -Filter "ProcessId = $($_.Id)").CommandLine -like "*EProducts*"
    } | 
    Stop-Process -Force
```

## Prevention Tips

### 1. Always Stop Properly
When stopping the application, use **Ctrl+C** in the terminal (not closing the window). This ensures proper cleanup.

### 2. Use Visual Studio Debugger Stop
If running in Visual Studio, use the **Stop** button (Shift+F5) instead of closing windows.

### 3. Check Before Starting
Before starting the API, verify the port is free:
```powershell
netstat -ano | findstr :7152 | findstr LISTENING
```

If this returns nothing, the port is free!

### 4. Use Different Ports (Last Resort)
If the port conflict persists, you can change the ports:

**EProducts.Api\Properties\launchSettings.json**:
```json
{
  "profiles": {
    "https": {
      "applicationUrl": "https://localhost:7153;http://localhost:5098"
    }
  }
}
```

**Then update EProducts.Web\appsettings.json**:
```json
{
  "ServiceUrls": {
    "ProductAPI": "https://localhost:7153"
  }
}
```

## Understanding TIME_WAIT

When you see connections in `TIME_WAIT` status:
```
TCP    127.0.0.1:51712        127.0.0.1:7152         TIME_WAIT       0
```

**This is normal!** 
- TIME_WAIT means the connection was recently closed
- The OS keeps it reserved for 30-120 seconds
- It will clear automatically
- It does NOT prevent new LISTENING connections

## Common Scenarios

### Scenario 1: Previous Debug Session Didn't Stop
**Symptom**: Port in use after stopping Visual Studio debugger

**Solution**: 
```powershell
Get-Process -Name dotnet | Stop-Process -Force
```

### Scenario 2: Multiple Instances Running
**Symptom**: Started the API multiple times

**Solution**:
```powershell
# Find all instances
netstat -ano | findstr :7152 | findstr LISTENING

# Stop all dotnet processes
Get-Process -Name dotnet | Stop-Process -Force
```

### Scenario 3: Different Application Using the Port
**Symptom**: Another application is legitimately using port 7152

**Solution**: Change EProducts to use different ports (see "Use Different Ports" above)

### Scenario 4: Visual Studio Held the Process
**Symptom**: Closed Visual Studio but process still running

**Solution**:
```powershell
# Find and stop the orphaned process
Get-Process -Name dotnet -ErrorAction SilentlyContinue | 
    Where-Object { $_.StartTime -lt (Get-Date).AddHours(-1) } | 
    Stop-Process -Force
```

## Quick Reference Commands

```powershell
# Check if port is in use
netstat -ano | findstr :7152

# Find all dotnet processes
Get-Process -Name dotnet

# Stop all dotnet processes
Get-Process -Name dotnet | Stop-Process -Force

# Stop specific process by PID
Stop-Process -Id <PID> -Force

# Wait for TIME_WAIT to clear (optional)
Start-Sleep -Seconds 30
```

## Startup Checklist

Before starting EProducts:

1. ✅ Check port 7152 is free: `netstat -ano | findstr :7152 | findstr LISTENING`
2. ✅ Check port 7127 is free: `netstat -ano | findstr :7127 | findstr LISTENING`
3. ✅ No output = ports are free!
4. ✅ Start API first, then Web

## Need More Help?

If you continue to have port conflicts:

1. **Restart your computer** - This clears all TIME_WAIT connections and orphaned processes
2. **Check Task Manager** - Look for multiple dotnet.exe processes
3. **Check Windows Services** - Make sure no service is using these ports
4. **Change the ports** - Use different port numbers as described above

## Prevention Script

Add this to your startup routine:

```powershell
# cleanup-and-start.ps1
Write-Host "Cleaning up old processes..." -ForegroundColor Yellow
Get-Process -Name dotnet -ErrorAction SilentlyContinue | 
    Where-Object {
        (Get-CimInstance Win32_Process -Filter "ProcessId = $($_.Id)").CommandLine -like "*EProducts*"
    } | 
    Stop-Process -Force

Write-Host "Waiting for ports to clear..." -ForegroundColor Yellow
Start-Sleep -Seconds 3

Write-Host "Starting API..." -ForegroundColor Green
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd 'EProducts.Api'; dotnet run --launch-profile https"

Start-Sleep -Seconds 10

Write-Host "Starting Web..." -ForegroundColor Green
Start-Process pwsh -ArgumentList "-NoExit", "-Command", "cd 'EProducts.Web'; dotnet run"

Write-Host "Applications starting!" -ForegroundColor Cyan
```

---

**Remember**: Always use **Ctrl+C** to stop your applications properly! 🛑
