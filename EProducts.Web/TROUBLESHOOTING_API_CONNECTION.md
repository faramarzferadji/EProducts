# Troubleshooting: Products API Connection Error

## Error Message
```
'S' is an invalid start of a value. Path: $ | LineNumber: 0 | BytePositionInLine: 0.
```

## Root Cause
This error occurs when the Web application tries to parse non-JSON content (like HTML error pages or plain text) as JSON. This typically happens when:

1. ❌ **The API is not running**
2. ❌ **Wrong API URL configured**
3. ❌ **API is returning error pages instead of JSON**

## Solution Steps

### Step 1: Check if EProducts.Api is Running

**Option A: Using Visual Studio**
1. Right-click on the **Solution** in Solution Explorer
2. Select **"Set Startup Projects..."**
3. Choose **"Multiple startup projects"**
4. Set both **EProducts.Api** and **EProducts.Web** to **"Start"**
5. Click OK and press F5

**Option B: Using Command Line**
```powershell
# Terminal 1 - Start the API
cd C:\Users\ferad\source\repos\EProducts\EProducts.Api
dotnet run

# Terminal 2 - Start the Web App
cd C:\Users\ferad\source\repos\EProducts\EProducts.Web
dotnet run
```

### Step 2: Verify API URL

1. Check `EProducts.Web\appsettings.json`:
   ```json
   "ServiceUrls": {
     "ProductAPI": "https://localhost:7151"
   }
   ```

2. Check `EProducts.Api\Properties\launchSettings.json`:
   ```json
   "applicationUrl": "https://localhost:7151;http://localhost:5097"
   ```

3. Make sure the ports match!

### Step 3: Test API Directly

Open a browser or use PowerShell to test:

**Browser:**
- Navigate to: `https://localhost:7151/api/Products`
- You should see JSON response

**PowerShell:**
```powershell
Invoke-WebRequest -Uri "https://localhost:7151/api/Products" -SkipCertificateCheck | Select-Object -ExpandProperty Content
```

### Step 4: Check for Common Issues

#### Issue 1: Port Already in Use
```powershell
# Check if port 7151 is in use
netstat -ano | findstr :7151

# If in use, kill the process
taskkill /PID [process_id] /F
```

#### Issue 2: SSL Certificate Issues
```powershell
# Trust development certificate
dotnet dev-certs https --trust
```

#### Issue 3: Database Not Created
```powershell
# In EProducts.Api directory
dotnet ef database update
```

#### Issue 4: NuGet Restore Required
```powershell
# Restore packages
dotnet restore
```

## Quick Fix Commands

Run these commands in order:

```powershell
# Navigate to solution directory
cd C:\Users\ferad\source\repos\EProducts

# Restore all packages
dotnet restore

# Build solution
dotnet build

# Run API (in Terminal 1)
cd EProducts.Api
dotnet run

# In a new terminal, run Web (in Terminal 2)
cd C:\Users\ferad\source\repos\EProducts\EProducts.Web
dotnet run
```

## Expected Output

When API is running correctly, you should see:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7151
      Now listening on: http://localhost:5097
```

When you navigate to Products page, you should see:
- ✅ List of products (or empty list if no products yet)
- ✅ No error messages

## Testing After Fix

1. **Start API first**: Make sure API console shows "Now listening on..."
2. **Start Web second**: Open web app
3. **Navigate to Products**: Click Products in menu
4. **Verify**: Should see product grid (even if empty)

## Adding Sample Products

If Products API is running but no products exist:

**Option A: Use Swagger/Scalar**
1. Navigate to: `https://localhost:7151/scalar/v1`
2. Find POST /api/Products
3. Click "Try it out"
4. Enter sample data:
   ```json
   {
     "name": "Sample Product",
     "price": 29.99,
     "description": "This is a test product",
     "imageUrl": "https://via.placeholder.com/300"
   }
   ```
5. Click Execute

**Option B: Use Products Web Interface**
1. Go to Products page
2. Click "Add New Product"
3. Fill in the form
4. Click "Create Product"

## Still Not Working?

### Check Logs

**API Logs:**
Look for errors in the API console output

**Web Logs:**
Look for errors in the Web console output, specifically:
- "Cannot connect to Products API"
- "Invalid response from API"
- HTTP status codes

### Verify Configuration

Run this PowerShell script to check configuration:

```powershell
# Check appsettings.json
Get-Content "EProducts.Web\appsettings.json" | Select-String "ProductAPI"

# Check launchSettings.json
Get-Content "EProducts.Api\Properties\launchSettings.json" | Select-String "applicationUrl"

# Test API connectivity
try {
    $response = Invoke-WebRequest -Uri "https://localhost:7151/api/Products" -SkipCertificateCheck
    Write-Host "✅ API is accessible!" -ForegroundColor Green
    Write-Host "Response: $($response.Content)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ Cannot connect to API" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Yellow
}
```

## Prevention

To avoid this error in the future:

1. **Always start API before Web**
2. **Use Multiple Startup Projects** in Visual Studio
3. **Check console for "Now listening on"** messages
4. **Keep both running** while testing

## Contact/Support

If the issue persists:
1. Check console output for both API and Web
2. Look for specific error messages
3. Check Windows Firewall settings
4. Verify antivirus isn't blocking localhost connections
