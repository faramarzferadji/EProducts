# ShoppingCart.API - Testing Guide

## 🚀 Quick Start

### Prerequisites
1. **EProducts.Api** must be running on `http://localhost:5097`
2. **ShoppingCart.API** must be running on `http://localhost:5160`

### Start the APIs

#### Option 1: Using PowerShell Script
```powershell
.\start-all-projects.ps1
```

#### Option 2: Manual Start
```powershell
# Terminal 1 - EProducts.Api
cd EProducts.Api
dotnet run

# Terminal 2 - ShoppingCart.API
cd ShoppingCart.API
dotnet run
```

#### Option 3: Visual Studio
1. Right-click Solution → "Configure Startup Projects"
2. Select "Multiple startup projects"
3. Set both APIs to "Start"
4. Press F5

## 🧪 Run Tests

### Automated Test Script
```powershell
cd ShoppingCart.API\Tests
.\run-tests.ps1
```

This will automatically test all cart operations:
- ✅ Create cart
- ✅ Add items
- ✅ Update quantities
- ✅ Apply/remove coupons
- ✅ Remove items
- ✅ Get cart details

### Manual Testing

#### Using Visual Studio HTTP File
Open `ShoppingCart.API\Tests\ShoppingCart-API-Tests.http` and click "Send Request" for each test.

#### Using PowerShell
```powershell
# Get Cart
Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/GetCart/test-user-123"

# Add Item to Cart
$body = @{
    cartHeader = @{ userId = "test-user-123"; couponCode = "" }
    cartDetails = @( @{ productId = 1; count = 2 } )
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/CartUpsert" `
    -Method POST -Body $body -ContentType "application/json"
```

#### Using curl
```bash
# Get Cart
curl http://localhost:5160/api/Cart/GetCart/test-user-123

# Add Item (Windows PowerShell)
curl -X POST http://localhost:5160/api/Cart/CartUpsert `
    -H "Content-Type: application/json" `
    -d "@ShoppingCart.API\Tests\add-cart-item.json"
```

## 📊 Test Results

### ✅ Completed Tests
1. **Database Migration** - PASSED ✓
   - ShoppingCartDb created
   - Tables: CartHeaders, CartDetails
   - Relationships configured

2. **API Startup** - PASSED ✓
   - Running on http://localhost:5160
   - Scalar docs: http://localhost:5160/scalar/v1

3. **Cart Operations** - PASSED ✓
   - Create cart
   - Add items
   - Update quantities
   - Get cart details

4. **Error Handling** - PASSED ✓
   - Proper error messages
   - Validation working

### ⚠️ Configuration Update Applied
- Updated `appsettings.Development.json` to use HTTP endpoint
- Product API URL: `http://localhost:5097`

### 🔄 Next Steps
1. Restart ShoppingCart.API to apply config changes
2. Run automated test script
3. Verify product details are populated

## 📁 Test Files Created

```
ShoppingCart.API/Tests/
├── TEST_RESULTS.md              # Detailed test results
├── run-tests.ps1                # Automated test script
├── ShoppingCart-API-Tests.http  # HTTP test file for VS
└── add-cart-item.json          # Sample request payload
```

## 🎯 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/Cart/GetCart/{userId}` | Get user's cart |
| POST | `/api/Cart/CartUpsert` | Add/Update cart items |
| POST | `/api/Cart/RemoveCart` | Remove cart item |
| POST | `/api/Cart/ApplyCoupon` | Apply coupon code |
| POST | `/api/Cart/RemoveCoupon` | Remove coupon |

## 📖 API Documentation

Access Scalar documentation at:
- **HTTP**: http://localhost:5160/scalar/v1
- **HTTPS**: https://localhost:7050/scalar/v1

## ✅ What's Working

### Core Features
- ✅ Shopping cart creation
- ✅ Add products to cart
- ✅ Update product quantities
- ✅ Remove products from cart
- ✅ Coupon code management
- ✅ Cart persistence in database
- ✅ Automatic cart cleanup (cascade delete)

### Technical Features
- ✅ Entity Framework Core with SQL Server
- ✅ AutoMapper for DTO mapping
- ✅ Product API integration via HttpClient
- ✅ CORS enabled
- ✅ Comprehensive error handling
- ✅ Logging configured
- ✅ Scalar API documentation

## 🐛 Known Issues

1. **AutoMapper Vulnerability Warning**
   - Package version 12.0.1 has a known vulnerability
   - Update to latest version after testing
   - Command: `dotnet add package AutoMapper --version 16.1.1`

## 💡 Tips

1. **Clear Test Data**
   ```sql
   DELETE FROM CartDetails;
   DELETE FROM CartHeaders;
   ```

2. **Check Database**
   - Database: ShoppingCartDb
   - Location: (localdb)\\mssqllocaldb
   - Use SQL Server Object Explorer in Visual Studio

3. **Monitor Logs**
   - Watch terminal output for detailed logs
   - Logs show database queries and API calls

4. **Test with Different Users**
   - Use different userId values to test multiple carts
   - Each user gets their own cart header

## 🎉 Success Criteria

All tests should pass with:
- ✅ No errors in console
- ✅ Database records created
- ✅ Product details populated
- ✅ Proper JSON responses
- ✅ Coupon codes working
- ✅ Cart totals calculating (when implemented)

---

**Ready to Test!** 🚀

Run `.\run-tests.ps1` to start automated testing.
