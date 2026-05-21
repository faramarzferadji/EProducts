# Product Creation Diagnostics - Step by Step

## When you try to create a product, what happens?

Please check each scenario and tell me which one matches your experience:

### Scenario A: Form Validation Errors
**Symptoms:**
- Click "Create Product" button
- Page refreshes but stays on Create form
- Red error messages appear under fields
- See validation messages like "Product name is required" or "Price is required"

**If this is happening:**
- Check: Are you filling in both Name AND Price? (Both are required)
- Check: Is Price between 0.01 and 10,000?
- Check: Are there any red error messages on the form?

---

### Scenario B: Page Loads But Nothing Happens
**Symptoms:**
- Click "Create Product" button
- Page seems to refresh
- No error messages
- No success message
- Stay on Create page

**If this is happening:**
- Check browser console for JavaScript errors (F12 → Console tab)
- The form might not be submitting at all

---

### Scenario C: Gets Error Message "Cannot connect to API"
**Symptoms:**
- Click "Create Product"
- See error: "Cannot connect to Products API"
- OR error: "API Error: 400/500"

**If this is happening:**
- API is not running or not accessible
- Run: `netstat -ano | findstr :7152` to verify API is running

---

### Scenario D: Success Message But Product Not in List
**Symptoms:**
- Click "Create Product"
- See "Product created successfully" message
- Redirected to product list
- But product doesn't appear in the list

**If this is happening:**
- Database might not be saving
- API might be returning fake success

---

### Scenario E: API Returns 400 Bad Request
**Symptoms:**
- Click "Create Product"
- See error: "API Error: 400"
- OR see detailed JSON error about validation

**If this is happening:**
- JSON serialization issue
- Model validation issue on API side

---

## Immediate Diagnostic Steps

### Step 1: Check if API is Running
```powershell
netstat -ano | findstr :7152
```
**Expected:** Should show LISTENING on port 7152

### Step 2: Test API Directly
Open browser to: https://localhost:7152/scalar/v1

Try to create a product using Scalar (Swagger) UI:
1. Find POST /api/Products
2. Click "Try it out"
3. Enter JSON:
```json
{
  "name": "Test Product",
  "price": 99.99,
  "description": "Test",
  "imageUrl": "https://via.placeholder.com/300"
}
```
4. Click Execute

**If this works:** Problem is in EProducts.Web  
**If this fails:** Problem is in EProducts.Api

### Step 3: Check Browser Console
1. Open EProducts.Web in browser
2. Press F12 (Developer Tools)
3. Go to "Console" tab
4. Try to create a product
5. Look for red error messages

### Step 4: Check Network Tab
1. In browser dev tools (F12)
2. Go to "Network" tab
3. Try to create a product
4. Look for POST request to Products
5. Check:
   - Status code (should be 200 or 201)
   - Response body (what did API return?)

### Step 5: Enable Detailed Logging
Add this to `EProducts.Web\appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Debug",
      "EProducts.Web": "Debug"
    }
  }
}
```

Then check the console output when you try to create a product.

---

## Common Issues & Quick Fixes

### Issue 1: "The Name field is required"
**Fix:** Make sure you're typing in the Name field

### Issue 2: "The Price field is required"
**Fix:** Make sure you're entering a price (e.g., 99.99)

### Issue 3: Price validation error
**Fix:** Price must be between 0.01 and 10000 (use decimal, not comma)

### Issue 4: Form doesn't submit
**Fix:** Check browser console for JavaScript errors

### Issue 5: API not running
**Fix:** 
```powershell
cd EProducts.Api
dotnet run --launch-profile https
```

### Issue 6: Port 7152 already in use
**Fix:**
```powershell
Get-Process -Name dotnet | Stop-Process -Force
```

---

## What to Tell Me

Please provide:

1. **Which scenario (A-E) matches what you're seeing?**

2. **What error message do you see (if any)?**

3. **Browser Console errors (F12 → Console)?**

4. **Network tab status code?**
   - F12 → Network → Try to create product → Look at POST request

5. **Is API running?**
   - Run: `netstat -ano | findstr :7152`
   - Should see LISTENING

6. **Screenshots or exact error text** would be very helpful!

---

## Quick Test Script

Run this to test the full stack:

```powershell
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

Write-Host "`n=== Diagnostic Complete ===" -ForegroundColor Cyan
Write-Host "`nPlease share the results above!" -ForegroundColor Yellow
```

Save this as `diagnose.ps1` and run it, then share the output with me.
