# Product Creation - Fixed Issues

## What Was Fixed

### Problem 1: URL Validation Error
**Issue:** The `[Url]` validation attribute in both API and Web ProductDto models was rejecting relative paths like `/images/products/abc.jpg` because it expected full URLs like `https://example.com/image.jpg`.

**Solution:** 
- ✅ Removed `[Url]` validation attribute
- ✅ Changed to `[StringLength(500)]` for length validation only
- ✅ Added JavaScript validation for URL format (when user chooses URL option)
- ✅ Now accepts both relative paths (`/images/products/...`) and full URLs

### Problem 2: API Connection Error
**Issue:** Products API wasn't running, causing JSON deserialization errors.

**Solution:**
- ✅ Added better error messages
- ✅ Created Diagnostics page to check API status
- ✅ Added validation for API responses
- ✅ Created Start-EProducts.ps1 script for easy startup

## Files Changed

### API Changes
1. **EProducts.Api\Models\Dto\ProductDto.cs**
   - Changed from: `[Url(ErrorMessage = "Invalid URL format")]`
   - Changed to: `[StringLength(500, ErrorMessage = "Image URL cannot exceed 500 characters")]`

### Web Changes
1. **EProducts.Web\Models\ProductDto.cs**
   - Same change as API

2. **EProducts.Web\Views\Products\Create.cshtml**
   - Added JavaScript URL validation (optional, only for URL input)

3. **EProducts.Web\Views\Products\Edit.cshtml**
   - Added JavaScript URL validation (optional, only for URL input)

## Testing Guide

### Step 1: Start Both Applications

**Using PowerShell Script (Recommended):**
```powershell
cd C:\Users\ferad\source\repos\EProducts
.\Start-EProducts.ps1
```

**Or Manually:**
```powershell
# Terminal 1 - API
cd C:\Users\ferad\source\repos\EProducts\EProducts.Api
dotnet run

# Terminal 2 - Web
cd C:\Users\ferad\source\repos\EProducts\EProducts.Web
dotnet run
```

### Step 2: Verify API is Running

**Check Diagnostics Page:**
1. Open Web application
2. Click "Status" in navigation
3. Verify both APIs show "Healthy" (green badge)

**Expected Output:**
```
✅ Authentication API: Healthy
✅ Products API: Healthy
```

### Step 3: Test Product Creation with Image Upload

#### Test Case 1: Upload Image from PC
1. Navigate to Products → Create New Product
2. Fill in:
   - Name: "Test Product 1"
   - Price: 29.99
   - Description: "Test description"
3. Select **"Upload Image"** option
4. Click "Choose File" and select an image from your PC
5. Verify image preview appears
6. Click "Create Product"

**Expected Result:**
- ✅ Success message appears
- ✅ Redirected to Products list
- ✅ Product appears in grid with image
- ✅ No validation errors

#### Test Case 2: Use Image URL
1. Navigate to Products → Create New Product
2. Fill in:
   - Name: "Test Product 2"
   - Price: 49.99
   - Description: "Test with URL"
3. Select **"Image URL"** option
4. Enter: `https://via.placeholder.com/300`
5. Click "Create Product"

**Expected Result:**
- ✅ Success message appears
- ✅ Product appears with placeholder image
- ✅ No validation errors

#### Test Case 3: Use Relative Path URL
1. Navigate to Products → Create New Product
2. Fill in product details
3. Select **"Image URL"** option
4. Enter: `/images/products/test.jpg`
5. Click "Create Product"

**Expected Result:**
- ✅ Success message appears (even if image doesn't exist)
- ✅ No validation errors about URL format

#### Test Case 4: No Image
1. Navigate to Products → Create New Product
2. Fill in product details only
3. Leave image section at default
4. Click "Create Product"

**Expected Result:**
- ✅ Success message appears
- ✅ Product appears with placeholder icon
- ✅ No errors

### Step 4: Test Product Editing

#### Test Case 5: Edit with New Upload
1. Click "Edit" on any product
2. Select **"Upload New Image"**
3. Choose a different image
4. Click "Update Product"

**Expected Result:**
- ✅ Success message
- ✅ Image updated
- ✅ No errors

#### Test Case 6: Edit - Keep Current
1. Click "Edit" on any product
2. Select **"Keep Current"** (default option)
3. Change only the name or price
4. Click "Update Product"

**Expected Result:**
- ✅ Success message
- ✅ Image unchanged
- ✅ Other fields updated

### Step 5: Verify Data in API

**Check via Browser:**
Open: `https://localhost:7151/api/Products`

**Expected JSON Response:**
```json
{
  "isSuccess": true,
  "message": "Retrieved X products",
  "result": [
    {
      "productId": 1,
      "name": "Test Product 1",
      "price": 29.99,
      "description": "Test description",
      "imageUrl": "/images/products/guid.jpg"
    },
    {
      "productId": 2,
      "name": "Test Product 2",
      "price": 49.99,
      "description": "Test with URL",
      "imageUrl": "https://via.placeholder.com/300"
    }
  ]
}
```

## Common Test Scenarios

### Scenario 1: Large File Upload
**Test:** Try to upload a 10MB image
**Expected:** Alert message "File size must be less than 5MB"

### Scenario 2: Non-Image File
**Test:** Try to upload a PDF or TXT file
**Expected:** Alert message "Please select an image file"

### Scenario 3: Invalid URL Format
**Test:** In URL option, enter "notaurl"
**Expected:** Alert on blur "Please enter a valid URL..."

### Scenario 4: Empty Form
**Test:** Click Create without filling anything
**Expected:** Validation messages for required fields

## Validation Rules Summary

| Field | Validation | Message |
|-------|-----------|---------|
| Name | Required, Max 100 chars | "Product name is required" |
| Price | Required, 0.01-10000 | "Price is required" |
| Description | Optional, Max 500 chars | - |
| ImageUrl | Optional, Max 500 chars | - |
| Image File | Optional, Max 5MB, Image types only | - |

## Image URL Accepted Formats

✅ **Accepted:**
- Full URLs: `https://example.com/image.jpg`
- HTTP URLs: `http://example.com/image.jpg`
- Relative paths: `/images/products/abc.jpg`
- Subdirectories: `/assets/images/product.png`
- Empty (optional field)

❌ **Not Accepted:**
- Plain text without path: `image.jpg` (JavaScript warning)
- Invalid formats (JavaScript warning)

## Troubleshooting

### Issue: "Cannot connect to Products API"
**Solution:** 
1. Check Diagnostics page (`/Diagnostics`)
2. Ensure API is running (see green "Now listening on..." message)
3. Restart API if needed

### Issue: "Image not displaying"
**Solution:**
1. Check if image file exists in `wwwroot/images/products/`
2. For uploaded images, verify file was saved
3. For URL images, test URL in browser
4. Check browser console for 404 errors

### Issue: "Product created but no image"
**Solution:**
1. Verify you selected an image (upload or URL)
2. Check form submission includes image data
3. For uploads, check `wwwroot/images/products/` directory exists
4. Check console logs for save errors

### Issue: "Validation error on submit"
**Solution:**
1. Fill all required fields (Name, Price)
2. Ensure Price is between 0.01 and 10000
3. Check Name length (max 100 characters)
4. For URL option, use valid format

## Success Indicators

✅ You'll know everything works when:
1. Diagnostics page shows both APIs as "Healthy"
2. Can create products with uploaded images
3. Can create products with URL images
4. Can create products without images
5. Can edit products and change images
6. Products list displays correctly
7. Image preview works during creation
8. No validation errors for relative paths

## Database Verification

**Check Products in Database:**
```sql
-- If using SQL Server LocalDB
SELECT * FROM Products
ORDER BY ProductId DESC
```

You should see:
- ProductId (auto-increment)
- Name
- Price
- Description
- ImageUrl (relative path or full URL)

## Performance Notes

- ✅ Images stored locally (fast loading)
- ✅ File size limited to 5MB (prevents large uploads)
- ✅ Unique filenames (prevents overwrites)
- ✅ Validation on client and server (better UX)

## Next Steps After Verification

If all tests pass:
1. ✅ Product creation with image upload works
2. ✅ Product creation with URL works
3. ✅ Product editing works
4. ✅ No validation errors
5. ✅ API accepts relative paths

You can now:
- Add more products
- Upload product images
- Share image URLs
- Edit existing products
- Delete products

## Quick Reference: Common Commands

**Check API Status:**
```powershell
Invoke-WebRequest -Uri "https://localhost:7151/api/Products" -SkipCertificateCheck
```

**List Uploaded Images:**
```powershell
Get-ChildItem "EProducts.Web\wwwroot\images\products"
```

**Check Port Usage:**
```powershell
Get-NetTCPConnection -LocalPort 7151
```

**Clean Uploaded Images:**
```powershell
Remove-Item "EProducts.Web\wwwroot\images\products\*" -Exclude ".gitkeep"
```
