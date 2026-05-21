# Port Conflict - FIXED! ✅

## Problem
```
System.IO.IOException: Failed to bind to address http://127.0.0.1:5097: 
address already in use.
```

## Solution Applied

### ✅ Stopped the conflicting process:
- Process: `EProducts.Api` (PID: 11668)
- Port: 5097

### ✅ Verified all ports are now FREE:
- Port 5097 - FREE ✓ (EProducts.Api)
- Port 5160 - FREE ✓ (ShoppingCart.API)  
- Port 5008 - FREE ✓ (EProducts.Web)
- Port 7152 - FREE ✓ (EProducts.Api HTTPS)
- Port 7050 - FREE ✓ (ShoppingCart.API HTTPS)
- Port 7127 - FREE ✓ (EProducts.Web HTTPS)

## Tools Created

### 1. **stop-all-apis.ps1** - Stop All Running APIs
Automatically finds and stops all EProducts API instances.

**Usage**:
```powershell
.\stop-all-apis.ps1
```

### 2. **start-all-projects.ps1** - Updated
Now includes automatic cleanup:
- Stops any existing instances before starting
- Prevents port conflicts
- Launches all three projects

**Usage**:
```powershell
.\start-all-projects.ps1
```

## How to Start Your APIs Now

### Recommended Method:
```powershell
.\start-all-projects.ps1
```

This will:
1. ✅ Stop any running instances
2. ✅ Start EProducts.Api on http://localhost:5097
3. ✅ Start ShoppingCart.API on http://localhost:5160
4. ✅ Start EProducts.Web on http://localhost:5008

### Alternative - Visual Studio:
1. Press **Ctrl+F5** to start without debugging
2. Or press **F5** to start with debugging

## If You Get Port Conflicts Again

### Quick Fix:
```powershell
.\stop-all-apis.ps1
```

### Manual Check:
```powershell
# Check which process is using a port
Get-NetTCPConnection -LocalPort 5097 | Select-Object OwningProcess, @{Name="Process";Expression={(Get-Process -Id $_.OwningProcess).ProcessName}}

# Stop specific process
Stop-Process -Id <ProcessID> -Force
```

### Check All Ports:
```powershell
$ports = @(5097, 5160, 5008)
foreach ($port in $ports) {
    $conn = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    if ($conn) { 
        Write-Host "Port $port - IN USE ❌" 
    } else { 
        Write-Host "Port $port - FREE ✓" 
    }
}
```

## Summary

✅ **Problem**: Port 5097 was already in use  
✅ **Cause**: Previous EProducts.Api instance still running  
✅ **Fixed**: Stopped the process (PID 11668)  
✅ **Prevention**: Created stop-all-apis.ps1 script  
✅ **Status**: All ports are now FREE - Ready to start!  

## Next Steps

You can now run:
```powershell
.\start-all-projects.ps1
```

Or start manually from Visual Studio. The port conflict is resolved! 🎉
