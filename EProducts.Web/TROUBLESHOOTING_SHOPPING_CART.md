# Shopping Cart Troubleshooting Guide

## 🐛 Can't See Shopping Cart - Quick Fix

### Step 1: Check if You're Logged In
The shopping cart **requires authentication**. 

**Solution**:
1. Navigate to http://localhost:5008/Auth/Login
2. Login with your credentials
3. Then try accessing the cart again

### Step 2: Verify All APIs are Running

You need **3 services** running simultaneously:

| Service | Port | URL | Purpose |
|---------|------|-----|---------|
| **EProducts.Web** | 5008 | http://localhost:5008 | Web Application |
| **EProducts.Api** | 5097 | http://localhost:5097 | Products API |
| **ShoppingCart.API** | 5160 | http://localhost:5160 | Shopping Cart API |

**Quick Start All**:
```powershell
.\start-all-projects.ps1
```

**Or start manually**:
```powershell
# Terminal 1
cd EProducts.Api
dotnet run

# Terminal 2
cd ShoppingCart.API
dotnet run

# Terminal 3
cd EProducts.Web
dotnet run
```

### Step 3: Run Diagnostics

Navigate to: **http://localhost:5008/Cart/Diagnostics**

This will show you:
- ✅ If you're logged in (UserId in session)
- ✅ API connection status
- ✅ Cart API response
- ✅ Detailed error messages

### Step 4: Add Items to Cart

1. Go to http://localhost:5008/Products
2. Click on any product
3. Select quantity
4. Click "Add to Cart"
5. Check for success message

### Step 5: View Cart

- Click the cart icon in the navbar (🛒)
- Or navigate to http://localhost:5008/Cart

---

## 🔍 Common Issues & Solutions

### Issue 1: "Please login to view your cart"

**Cause**: Not authenticated

**Solution**:
1. Click "Login" in navbar
2. Or go to http://localhost:5008/Auth/Login
3. Enter your credentials
4. Try cart again

---

### Issue 2: Empty Cart / "Your cart is empty"

**Cause**: No items added to cart yet

**Solution**:
1. Navigate to Products page
2. Click on a product
3. Click "Add to Cart" button
4. Refresh cart page

---

### Issue 3: "Cannot connect to Shopping Cart API"

**Cause**: ShoppingCart.API is not running

**Solution**:
```powershell
cd ShoppingCart.API
dotnet run
```

Verify it's running by checking: http://localhost:5160/scalar/v1

---

### Issue 4: Cart shows but products are missing details

**Cause**: EProducts.Api is not running

**Solution**:
```powershell
cd EProducts.Api
dotnet run
```

Verify it's running by checking: http://localhost:5097/scalar/v1

---

### Issue 5: Cart icon not visible in navbar

**Cause**: Cart icon only shows when logged in

**Solution**:
1. Login first
2. Cart icon will appear next to Logout button

---

### Issue 6: "Add to Cart" button doesn't work

**Check**:
1. Are you on the product details page?
2. Is ShoppingCart.API running?
3. Check browser console for errors (F12)
4. Check network tab for failed requests

**Solution**:
- Ensure all APIs are running
- Check browser console for JavaScript errors
- Verify anti-forgery token is present

---

## 🧪 Testing Checklist

Use this checklist to verify everything works:

- [ ] **Login**
  - [ ] Navigate to /Auth/Login
  - [ ] Enter credentials
  - [ ] See welcome message with your name

- [ ] **APIs Running**
  - [ ] EProducts.Api on port 5097
  - [ ] ShoppingCart.API on port 5160
  - [ ] EProducts.Web on port 5008

- [ ] **View Products**
  - [ ] Go to /Products
  - [ ] See list of products
  - [ ] Click on a product

- [ ] **Add to Cart**
  - [ ] On product details page
  - [ ] Select quantity
  - [ ] Click "Add to Cart"
  - [ ] See success message

- [ ] **View Cart**
  - [ ] Click cart icon in navbar
  - [ ] Or go to /Cart
  - [ ] See added products
  - [ ] See product images, names, prices
  - [ ] See quantity controls

- [ ] **Update Quantity**
  - [ ] Click + or - buttons
  - [ ] Verify quantity changes
  - [ ] See total update

- [ ] **Remove Item**
  - [ ] Click Remove button
  - [ ] Confirm dialog
  - [ ] Item removed
  - [ ] Cart updates

---

## 🔬 Advanced Diagnostics

### Check Session Data

Navigate to: http://localhost:5008/Cart/Diagnostics

This shows:
- Session ID
- UserId (must not be NULL)
- UserEmail
- UserName
- API response details

### Check Logs

Watch the terminal output for:
```
Cart Index accessed. UserId from session: {UserId}
Calling CartService.GetCartByUserIdAsync for user: {UserId}
CartService response - IsSuccess: {IsSuccess}
Cart deserialized successfully. Cart details count: {Count}
```

### Test API Directly

**Test ShoppingCart.API**:
```powershell
# Get cart (replace test-user with your userId)
Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/GetCart/test-user"
```

**Test Add to Cart**:
```powershell
$body = @{
    cartHeader = @{ userId = "your-user-id" }
    cartDetails = @( @{ productId = 1; count = 2 } )
} | ConvertTo-Json -Depth 3

Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/CartUpsert" `
    -Method POST -Body $body -ContentType "application/json"
```

---

## 📊 Expected Behavior

### When Cart is Empty:
- Shows "Your cart is empty" message
- Shows "Continue Shopping" button
- Cart icon shows 0 badge

### When Cart Has Items:
- Shows product image
- Shows product name
- Shows unit price
- Shows quantity with +/- buttons
- Shows line total (price × quantity)
- Shows order summary
- Shows grand total
- Shows "Proceed to Checkout" button

---

## 🛠️ Quick Fixes

### Reset Everything:
```powershell
# Stop all APIs
.\stop-all-apis.ps1

# Start fresh
.\start-all-projects.ps1
```

### Clear Session:
1. Logout
2. Clear browser cookies
3. Close browser
4. Login again

### Rebuild Solution:
```powershell
dotnet clean
dotnet build
```

### Reset Database (if needed):
```powershell
cd ShoppingCart.API
dotnet ef database drop -f
dotnet ef database update
```

---

## 📝 Debug Checklist

If cart still doesn't work, check:

1. **Browser Console** (F12):
   - Any JavaScript errors?
   - Any failed network requests?
   - Any 404 or 500 errors?

2. **Application Logs**:
   - Check terminal output for errors
   - Look for "Cart Index accessed" message
   - Check API response status

3. **Session**:
   - Go to /Cart/Diagnostics
   - Verify UserId is not NULL
   - Verify SessionAvailable is true

4. **API Health**:
   - http://localhost:5160/scalar/v1 (ShoppingCart API docs)
   - http://localhost:5097/scalar/v1 (Products API docs)
   - Both should load successfully

5. **Database**:
   - Check ShoppingCartDb exists
   - Check CartHeaders and CartDetails tables exist
   - Verify migrations applied

---

## ✅ Success Indicators

You'll know it's working when:
- ✅ Cart icon appears in navbar when logged in
- ✅ "Add to Cart" shows success message
- ✅ Cart page shows added products
- ✅ Product images load correctly
- ✅ Quantity buttons work
- ✅ Order summary calculates correctly
- ✅ Remove button works

---

## 🆘 Still Not Working?

### Get Detailed Info:

1. **Visit Diagnostics Page**:
   http://localhost:5008/Cart/Diagnostics

2. **Check all logs**:
   - Look at all 3 terminal windows
   - Note any error messages

3. **Test APIs independently**:
   - Test ShoppingCart.API with Scalar
   - Test adding cart via Postman/curl

4. **Share error details**:
   - Session information from diagnostics
   - API response from diagnostics
   - Browser console errors
   - Terminal error messages

---

## 🚀 Quick Test Script

Run this to test everything:

```powershell
Write-Host "Testing Shopping Cart..." -ForegroundColor Cyan

# Test if APIs are running
Write-Host "`nChecking APIs..." -ForegroundColor Yellow
try {
    Invoke-RestMethod -Uri "http://localhost:5160/scalar/v1" -ErrorAction Stop | Out-Null
    Write-Host "✓ ShoppingCart.API is running" -ForegroundColor Green
} catch {
    Write-Host "✗ ShoppingCart.API is NOT running" -ForegroundColor Red
}

try {
    Invoke-RestMethod -Uri "http://localhost:5097/scalar/v1" -ErrorAction Stop | Out-Null
    Write-Host "✓ EProducts.Api is running" -ForegroundColor Green
} catch {
    Write-Host "✗ EProducts.Api is NOT running" -ForegroundColor Red
}

try {
    Invoke-RestMethod -Uri "http://localhost:5008" -ErrorAction Stop | Out-Null
    Write-Host "✓ EProducts.Web is running" -ForegroundColor Green
} catch {
    Write-Host "✗ EProducts.Web is NOT running" -ForegroundColor Red
}

Write-Host "`nNext steps:" -ForegroundColor Cyan
Write-Host "1. Login at http://localhost:5008/Auth/Login"
Write-Host "2. Visit diagnostics at http://localhost:5008/Cart/Diagnostics"
Write-Host "3. Add products from http://localhost:5008/Products"
Write-Host "4. View cart at http://localhost:5008/Cart"
```

Save as `test-cart.ps1` and run with `.\test-cart.ps1`

---

**Most common fix**: Just login first, then try the cart! 🛒
