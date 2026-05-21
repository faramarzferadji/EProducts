# 🔧 API Connection Error - SOLVED

## The Problem
Error message: `'S' is an invalid start of a value. Path: $ | LineNumber: 0 | BytePositionInLine: 0.`

This error occurs when **EProducts.Api is not running** and the Web application tries to connect to it.

## ✅ SOLUTION: Start the API First!

### Quick Start (Easiest Method)

**Run the PowerShell script:**
```powershell
cd C:\Users\ferad\source\repos\EProducts
.\Start-EProducts.ps1
```

This will automatically start both applications in separate windows.

---

### Manual Start (Alternative)

**Option 1: Using Two Terminals**

Terminal 1 - Start API:
```powershell
cd C:\Users\ferad\source\repos\EProducts\EProducts.Api
dotnet run
```

Terminal 2 - Start Web (after API is running):
```powershell
cd C:\Users\ferad\source\repos\EProducts\EProducts.Web
dotnet run
```

**Option 2: Using Visual Studio**

1. Right-click on **Solution** in Solution Explorer
2. Select **"Set Startup Projects..."**
3. Choose **"Multiple startup projects"**
4. Set both projects to **"Start"**:
   - EProducts.Api → Start
   - EProducts.Web → Start
5. Click OK
6. Press F5 to run

---

## 🩺 Verify Everything is Working

### Step 1: Check API is Running
Open browser: `https://localhost:7151/scalar/v1`
- ✅ Should see API documentation

### Step 2: Check Diagnostics Page
In the Web app, click **"Status"** in the navigation menu
- ✅ Both APIs should show "Healthy"
- ❌ If unhealthy, API is not running

### Step 3: Test Products Page
Click **"Products"** in the navigation menu
- ✅ Should see products grid (even if empty)
- ❌ If error appears, check Diagnostics page

---

## 📍 What We Fixed

### 1. **Improved Error Messages**
Updated `ProductService.cs` to provide clearer error messages:
- "Cannot connect to Products API. Please ensure it is running."
- "Invalid response from API. Please ensure the Products API is running at the configured URL."

### 2. **Added Response Validation**
The service now checks:
- ✅ HTTP status code
- ✅ Response content type
- ✅ JSON format validity

### 3. **Created Diagnostics Page**
New page at `/Diagnostics` shows:
- ✅ API URLs configuration
- ✅ Connection status (Healthy/Unhealthy)
- ✅ Status codes
- ✅ Error messages
- ✅ Troubleshooting steps

### 4. **Added Status Link**
New "Status" link in navigation menu (⚠️ warning color) for quick access

### 5. **Created Documentation**
- ✅ `TROUBLESHOOTING_API_CONNECTION.md` - Complete troubleshooting guide
- ✅ `Start-EProducts.ps1` - Quick start script

---

## 🎯 Remember

**ALWAYS start the API before the Web application!**

The correct order is:
1. ✅ Start EProducts.Api
2. ✅ Wait for "Now listening on: https://localhost:7151"
3. ✅ Start EProducts.Web
4. ✅ Open browser and use the application

---

## 🔍 Quick Diagnostics Commands

**Check if API is running:**
```powershell
Test-NetConnection -ComputerName localhost -Port 7151
```

**Test API endpoint:**
```powershell
Invoke-WebRequest -Uri "https://localhost:7151/api/Products" -SkipCertificateCheck
```

**Check what's using the port:**
```powershell
Get-NetTCPConnection -LocalPort 7151 | Select-Object State, OwningProcess
```

---

## 📚 Files Updated

1. **EProducts.Web\Services\ProductService.cs**
   - Added response validation
   - Improved error messages
   - Added specific exception handling

2. **EProducts.Web\Controllers\DiagnosticsController.cs** (NEW)
   - Health check functionality
   - API status monitoring

3. **EProducts.Web\Views\Diagnostics\Index.cshtml** (NEW)
   - Visual status dashboard
   - Troubleshooting guide

4. **EProducts.Web\Views\Shared\_Layout.cshtml**
   - Added "Status" link in navigation

5. **Start-EProducts.ps1** (NEW)
   - Automated startup script

6. **TROUBLESHOOTING_API_CONNECTION.md** (NEW)
   - Complete troubleshooting documentation

---

## 🎉 Success Indicators

You'll know everything is working when:
- ✅ No error messages on Products page
- ✅ Diagnostics page shows all APIs as "Healthy"
- ✅ Products grid loads (even if empty)
- ✅ Can create, edit, and delete products

---

## 💡 Pro Tips

1. **Bookmark the Diagnostics page** for quick status checks
2. **Use the Start-EProducts.ps1 script** to avoid manual setup
3. **Check Status link (yellow)** before reporting issues
4. **Set Multiple Startup Projects** in Visual Studio for convenience

---

## 📞 Still Having Issues?

If problems persist after starting the API:

1. ✅ Check Diagnostics page (`/Diagnostics`)
2. ✅ Look at console output from both applications
3. ✅ Verify ports 7151 and 7115 are available
4. ✅ Trust development certificates: `dotnet dev-certs https --trust`
5. ✅ Check firewall/antivirus settings
6. ✅ Try restarting both applications

---

**Last Updated:** 2026-04-16  
**Status:** ✅ Issue Resolved - API must be running before Web app
