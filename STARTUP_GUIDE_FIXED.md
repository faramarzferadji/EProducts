# EProducts - Complete Startup Guide

## ✅ SOLUTION: API Must Run with HTTPS Profile

The error "API Error: InternalServerError" occurs because the API is running on HTTP only, but the Web app expects HTTPS.

---

## 🚀 Quick Start (Correct Way)

### Method 1: PowerShell Script (Updated)
```powershell
# Terminal 1 - API with HTTPS
cd C:\Users\ferad\source\repos\EProducts\EProducts.Api
dotnet run --launch-profile https

# Wait for: "Now listening on: https://localhost:7151"

# Terminal 2 - Web
cd C:\Users\ferad\source\repos\EProducts\EProducts.Web
dotnet run
```

### Method 2: Visual Studio (Recommended)
1. Right-click **Solution** → "Set Startup Projects"
2. Select **"Multiple startup projects"**
3. Set:
   - ✅ **EProducts.Api** → Start
   - ✅ **EProducts.Web** → Start
4. **IMPORTANT**: For EProducts.Api:
   - Right-click **EProducts.Api** → Properties
   - Go to **Debug** → **Launch Profiles**
   - Select **"https"** profile (not "http")
5. Press **F5**

---

## ⚠️ Common Mistake

**WRONG:**
```powershell
dotnet run  # Uses default "http" profile → Port 5097 only
```

**CORRECT:**
```powershell
dotnet run --launch-profile https  # Port 7151 HTTPS + 5097 HTTP
```

---

## 🔍 How to Verify

### Step 1: Check API is Running on HTTPS
When you start the API, you should see:
```
✅ info: Now listening on: https://localhost:7151
✅ info: Now listening on: http://localhost:5097
```

**If you only see:**
```
❌ info: Now listening on: http://localhost:5097
```
Then you're using the wrong profile!

### Step 2: Test API Endpoint
Open browser: `https://localhost:7151/scalar/v1`
- ✅ Should see Scalar API documentation
- ✅ Try the GET /api/Products endpoint

### Step 3: Check Diagnostics
In Web app, click **"Status"** → Both should be green:
- ✅ Authentication API: Healthy
- ✅ Products API: Healthy

---

## 📋 Startup Checklist

Before using the application:

1. ✅ **API is running** with HTTPS profile
2. ✅ Console shows `Now listening on: https://localhost:7151`
3. ✅ Can access `https://localhost:7151/scalar/v1` in browser
4. ✅ Web app **Status** page shows both APIs healthy
5. ✅ Database has been created (`dotnet ef database update`)

---

## 🛠️ Troubleshooting

### Issue: "API Error: InternalServerError"
**Cause:** API running on HTTP, Web expects HTTPS

**Solution:**
```powershell
# Stop current API (Ctrl+C)
# Restart with HTTPS profile:
dotnet run --launch-profile https
```

### Issue: "Cannot connect to Products API"
**Cause:** API not running at all

**Solution:**
```powershell
cd EProducts.Api
dotnet run --launch-profile https
```

### Issue: Database errors
**Solution:**
```powershell
cd EProducts.Api
dotnet ef database update
```

### Issue: Port already in use
**Solution:**
```powershell
# Find process using port 7151
Get-Process -Id (Get-NetTCPConnection -LocalPort 7151).OwningProcess

# Kill it
Stop-Process -Id <PID> -Force

# Or restart your computer
```

### Issue: Certificate errors
**Solution:**
```powershell
dotnet dev-certs https --trust
```

---

## 📝 Updated Start Script

Save this as `Start-EProducts-Fixed.ps1`:

```powershell
# EProducts - Fixed Startup Script

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " EProducts - Starting Applications" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$rootPath = "C:\Users\ferad\source\repos\EProducts"

# Start API with HTTPS profile
Write-Host "Starting EProducts.Api with HTTPS..." -ForegroundColor Green
$apiPath = Join-Path $rootPath "EProducts.Api"
$apiProcess = Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "cd '$apiPath'; Write-Host 'Starting API with HTTPS profile...' -ForegroundColor Green; dotnet run --launch-profile https"
) -PassThru

Write-Host "✓ API starting in new window" -ForegroundColor Green
Write-Host "   Waiting 8 seconds for API to initialize..." -ForegroundColor Yellow
Start-Sleep -Seconds 8

# Test API
Write-Host "Testing API connection..." -ForegroundColor Yellow
try {
    $null = Invoke-WebRequest -Uri "https://localhost:7151/api/Products" -SkipCertificateCheck -TimeoutSec 5 -ErrorAction Stop
    Write-Host "✓ API is responding!" -ForegroundColor Green
} catch {
    Write-Host "⚠️  API might still be starting..." -ForegroundColor Yellow
}
Write-Host ""

# Start Web
Write-Host "Starting EProducts.Web..." -ForegroundColor Green
$webPath = Join-Path $rootPath "EProducts.Web"
Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "cd '$webPath'; Write-Host 'Starting Web Application...' -ForegroundColor Green; dotnet run"
)

Write-Host "✓ Web application starting in new window" -ForegroundColor Green
Write-Host ""

Write-Host "========================================" -ForegroundColor Green
Write-Host " Applications Started!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "📌 Next Steps:" -ForegroundColor Yellow
Write-Host "   1. Check API window shows: 'Now listening on: https://localhost:7151'" -ForegroundColor White
Write-Host "   2. Check Web window for the URL (usually https://localhost:XXXX)" -ForegroundColor White
Write-Host "   3. Open that URL in your browser" -ForegroundColor White
Write-Host "   4. Click 'Status' to verify both APIs are healthy" -ForegroundColor White
Write-Host "   5. Navigate to 'Products' to start using the app" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to exit (apps will keep running)..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
```

---

## 🎯 Success Indicators

You'll know everything is correct when:

1. ✅ API console shows **both** HTTP and HTTPS:
   ```
   Now listening on: https://localhost:7151
   Now listening on: http://localhost:5097
   ```

2. ✅ Browser can access: `https://localhost:7151/scalar/v1`

3. ✅ Web app Status page shows:
   ```
   Products API: ✅ Healthy
   ```

4. ✅ Can create products without errors

---

## 📊 Configuration Summary

| Component | URL | Notes |
|-----------|-----|-------|
| Auth API | https://localhost:7115 | MyScalar1.Auth |
| Products API | https://localhost:7151 | **Must use HTTPS profile** |
| Products API (HTTP) | http://localhost:5097 | Available but Web uses HTTPS |
| Web App | https://localhost:XXXX | Port varies, check console |

---

## 🔑 Key Points

1. **Always use `--launch-profile https`** when starting API from command line
2. **In Visual Studio**, select "https" profile in debug settings
3. **Check console output** for "Now listening on: https://localhost:7151"
4. **Use Diagnostics page** to verify API connectivity before creating products
5. **Database must be created** before first use (`dotnet ef database update`)

---

## 💡 Pro Tips

### Quick Health Check
```powershell
# Test API
Invoke-WebRequest https://localhost:7151/api/Products -SkipCertificateCheck

# Should return JSON with products (or empty list)
```

### View API Documentation
Open: `https://localhost:7151/scalar/v1`
- Try endpoints directly
- See request/response examples
- Test without using Web app

### Check Running Services
```powershell
# See what's listening on ports
Get-NetTCPConnection -LocalPort 7151,7115,5097 | 
    Select LocalPort, State, 
    @{Name='Process';Expression={(Get-Process -Id $_.OwningProcess).ProcessName}}
```

### Clean Start
```powershell
# Kill all dotnet processes
Get-Process dotnet | Stop-Process -Force

# Rebuild
dotnet clean
dotnet build

# Start fresh
cd EProducts.Api
dotnet run --launch-profile https
```

---

## 📱 Mobile/Remote Access

If you want to access from another device:

1. Update launchSettings.json:
```json
"applicationUrl": "https://0.0.0.0:7151;http://0.0.0.0:5097"
```

2. Add firewall rule for port 7151

3. Access via: `https://YOUR_IP:7151`

---

## ✅ Final Checklist

Before reporting any issues:

- [ ] API started with `--launch-profile https`
- [ ] Console shows `Now listening on: https://localhost:7151`
- [ ] Can access `https://localhost:7151/scalar/v1`
- [ ] Diagnostics page shows Products API as Healthy
- [ ] Database has been updated (`dotnet ef database update`)
- [ ] Development certificates are trusted
- [ ] No firewall/antivirus blocking localhost

If all checked and still having issues, check:
- API console for specific error messages
- Web console for request details
- Browser DevTools Network tab for actual errors
