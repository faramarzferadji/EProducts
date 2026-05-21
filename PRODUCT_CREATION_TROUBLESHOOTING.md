# Product Creation Troubleshooting Guide

## ✅ CURRENT STATUS

### API is Working!
I just tested the API directly and it **successfully created a product**:
```json
{
  "isSuccess": true,
  "message": "Product created successfully",
  "result": {
    "productId": 5,
    "name": "Test Product",
    "price": 29.99,
    "description": "Test description",
    "imageUrl": ""
  }
}
```

### AutoMapper Fixed
- ✅ Downgraded AutoMapper to 12.0.1
- ✅ AutoMapper.Extensions.Microsoft.DependencyInjection 12.0.1
- ✅ Versions now match (no more warning about version mismatch)

### Enhanced Logging Added
- ✅ Web app now logs:
  - JSON being sent to API
  - API response status and content
  - Detailed error messages

---

## 🧪 Testing Steps

### Step 1: Start Both Applications

**Terminal 1 - API:**
```powershell
cd C:\Users\ferad\source\repos\EProducts\EProducts.Api
dotnet run --launch-profile https
```
Wait for: `Now listening on: https://localhost:7151`

**Terminal 2 - Web:**
```powershell
cd C:\Users\ferad\source\repos\EProducts\EProducts.Web
dotnet run
```
Wait for Web URL (e.g., `https://localhost:XXXX`)

### Step 2: Check Diagnostics
1. Open Web app in browser
2. Click **"Status"** in navigation
3. Verify both APIs show **"Healthy"** (green)

### Step 3: Try Creating a Product

#### Test Case 1: Simple Product (No Image)
1. Go to **Products → Create New Product**
2. Fill in:
   - Name: `Test Product 1`
   - Price: `29.99`
   - Description: `Test description`
3. Leave image section as default (Upload Image selected, no file chosen)
4. Click **"Create Product"**

**Expected Result:**
- ✅ Success message
- ✅ Redirected to Products list
- ✅ Product appears in list

**If it fails:**
- Check Web console logs
- Look for lines starting with:
  - `info: Creating product - JSON: ...`
  - `info: API Response - Status: ...`
  - `error: API returned error: ...`

#### Test Case 2: Product with Image URL
1. Go to **Products → Create New Product**
2. Fill in product details
3. Select **"Image URL"**
4. Enter: `https://via.placeholder.com/300`
5. Click **"Create Product"**

**Expected Result:**
- ✅ Success message
- ✅ Product created with image URL

#### Test Case 3: Product with Uploaded Image
1. Go to **Products → Create New Product**
2. Fill in product details
3. Select **"Upload Image"**
4. Choose an image file (JPG, PNG, under 5MB)
5. Click **"Create Product"**

**Expected Result:**
- ✅ Success message
- ✅ Product created with uploaded image

---

## 📊 What to Check if It Fails

### Check Web Console Output
Look for these log messages:

**Success Pattern:**
```
info: Create product called - Name: Test Product, Price: 29.99, ImageFile: False, ImageUrl: 
info: No image file uploaded. ImageUrl from form: 
info: Creating product - JSON: {"productId":null,"name":"Test Product","price":29.99,"description":"Test description","imageUrl":""}
info: API Response - Status: 201, Content: {"isSuccess":true,"message":"Product created successfully","result":...
info: Product created successfully
```

**Error Pattern:**
```
error: API returned error: 500 - {"isSuccess":false,"message":"...","result":null}
```

### Check API Console Output
The API terminal should show request logs. If there's a 500 error, you'll see:
```
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      An unhandled exception has occurred while executing the request.
      [Exception details here]
```

### Common Issues and Solutions

#### Issue 1: "API Error: InternalServerError"
**Possible Causes:**
1. Database issue
2. AutoMapper issue (should be fixed now)
3. Validation error

**Solution:**
Check API console for the actual exception.

#### Issue 2: "Cannot connect to Products API"
**Solution:**
- API is not running
- Start API with `--launch-profile https`

#### Issue 3: "Invalid data"
**Solution:**
- Check required fields are filled
- Price must be between 0.01 and 10000
- Name required, max 100 characters

---

## 🔍 Debugging Commands

### Test API Directly
```powershell
# Test GET
Invoke-WebRequest https://localhost:7151/api/Products -SkipCertificateCheck

# Test POST
$body = @{
    name = "Test"
    price = 10
    description = "Desc"
    imageUrl = ""
} | ConvertTo-Json

Invoke-WebRequest -Uri "https://localhost:7151/api/Products" `
    -Method POST `
    -Body $body `
    -ContentType "application/json" `
    -SkipCertificateCheck
```

### Check Database
```powershell
# In API directory
dotnet ef database update

# Or use SQL Server Management Studio
# Connect to: (localdb)\mssqllocaldb
# Database: EProductsDb
# Query: SELECT * FROM Products
```

### View Logs in Real-Time
Both terminal windows show logs as they happen. Watch for:
- Request paths
- Status codes
- Error messages
- Stack traces

---

## 🎯 Expected Behavior

### When Creating Product
1. **Form Submission:**
   - User fills form
   - Clicks Create
   - Form data sent to Web controller

2. **Web Controller:**
   - Validates form data
   - Handles image upload (if any)
   - Calls ProductService

3. **ProductService:**
   - Serializes ProductDto to JSON
   - Sends POST to API
   - Receives response
   - Deserializes and returns

4. **API Controller:**
   - Receives JSON
   - Validates data
   - Maps to Products entity
   - Saves to database
   - Returns success response

5. **Web Controller:**
   - Receives success response
   - Sets TempData success message
   - Redirects to Index

### What Gets Logged

**Web App:**
```
info: Create product called - Name: X, Price: Y
info: Image saved successfully: /images/products/...  (if uploaded)
info: Creating product - JSON: {...}
info: API Response - Status: 201, Content: {...}
info: Product created successfully
```

**API:**
```
info: Executing endpoint 'POST /api/Products'
info: Product created successfully
info: Executed endpoint 'POST /api/Products'
```

---

## 🚨 Current Fixes Applied

1. ✅ **AutoMapper Version Fixed**
   - Downgraded to 12.0.1
   - Matches Extensions version
   - No more version mismatch

2. ✅ **Enhanced Logging**
   - Web controller logs all parameters
   - Service logs JSON and responses
   - Detailed error messages

3. ✅ **Form Field Fix**
   - Hidden ImageUrl field always present
   - Syncs with visible inputs
   - Prevents empty field issues

4. ✅ **Validation Updated**
   - Removed strict URL validation
   - Accepts relative paths
   - Accepts full URLs

5. ✅ **Error Handling Improved**
   - Catches specific exceptions
   - Returns detailed messages
   - Logs all errors

---

## 📋 Quick Checklist

Before creating a product:
- [ ] API running with HTTPS (`https://localhost:7151`)
- [ ] Web app running
- [ ] Status page shows both APIs healthy
- [ ] Database updated (`dotnet ef database update`)
- [ ] AutoMapper versions match (12.0.1)
- [ ] Both console windows visible for log monitoring

---

## 🎉 Next Steps

1. **Start both applications** (API first with HTTPS)
2. **Check Status page** (both healthy)
3. **Try creating a simple product** (no image)
4. **Watch console logs** in both windows
5. **If error occurs**, check logs for specific error message
6. **Share the error message** from logs for further help

The API is confirmed working. Any issue now should be visible in the detailed logs. Check the Web console output when you try to create a product and share what you see!
