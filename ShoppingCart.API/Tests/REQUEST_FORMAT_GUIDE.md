# ShoppingCart.API - Request Format Guide

## ✅ CORRECT Request Format

### CartUpsert - Add Item to Cart

#### Request Body Structure
```json
{
  "cartHeader": {
    "userId": "user-123"
  },
  "cartDetails": [
    {
      "productId": 1,
      "count": 2
    }
  ]
}
```

#### Important Notes:
- ✅ **DO** include: `userId` in cartHeader, `productId` and `count` in cartDetails
- ❌ **DON'T** include: `product`, `cartHeader` in cartDetails, `cartDetailsId`, `cartHeaderId`
- The `product` object is **populated automatically** when you GET the cart
- Only send `productId` and `count` when adding items

## ❌ INCORRECT Request Format

### This Will Cause Errors:
```json
{
  "cartHeader": {
    "userId": "user-123",
    "couponCode": ""
  },
  "cartDetails": [
    {
      "productId": 1,
      "count": 2,
      "product": {                    // ❌ DON'T SEND THIS
        "productId": 1,
        "name": "Product Name",
        "price": 99.99,
        "description": "...",
        "imageUrl": "..."
      }
    }
  ]
}
```

**Error you'll get**:
```json
{
  "errors": {
    "$.cartDetails[0].product.price": [
      "The JSON value could not be converted to System.Double."
    ]
  }
}
```

## 📋 All Request Examples

### 1. Add First Item to Cart
```http
POST http://localhost:5160/api/Cart/CartUpsert
Content-Type: application/json

{
  "cartHeader": {
    "userId": "customer-001",
    "couponCode": ""
  },
  "cartDetails": [
    {
      "productId": 1,
      "count": 2
    }
  ]
}
```

### 2. Add Another Product to Same Cart
```http
POST http://localhost:5160/api/Cart/CartUpsert
Content-Type: application/json

{
  "cartHeader": {
    "userId": "customer-001",
    "couponCode": ""
  },
  "cartDetails": [
    {
      "productId": 2,
      "count": 1
    }
  ]
}
```

### 3. Increase Quantity (Add More of Same Product)
```http
POST http://localhost:5160/api/Cart/CartUpsert
Content-Type: application/json

{
  "cartHeader": {
    "userId": "customer-001",
    "couponCode": ""
  },
  "cartDetails": [
    {
      "productId": 1,
      "count": 3
    }
  ]
}
```
**Result**: If product 1 had count=2, it will now have count=5 (2+3)

### 4. Apply Coupon
```http
POST http://localhost:5160/api/Cart/ApplyCoupon
Content-Type: application/json

{
  "cartHeader": {
    "userId": "customer-001",
    "couponCode": "SAVE10"
  }
}
```

### 5. Remove Coupon
```http
POST http://localhost:5160/api/Cart/RemoveCoupon
Content-Type: application/json

{
  "cartHeader": {
    "userId": "customer-001"
  }
}
```

### 6. Remove Cart Item
```http
POST http://localhost:5160/api/Cart/RemoveCart
Content-Type: application/json

1
```
**Note**: Send the `cartDetailsId` (number) directly, not in a JSON object

### 7. Get Cart
```http
GET http://localhost:5160/api/Cart/GetCart/customer-001
```

**Response** (with product details populated):
```json
{
  "result": {
    "cartHeader": {
      "cartHeaderId": 1,
      "userId": "customer-001",
      "couponCode": "",
      "discount": 0,
      "cartTotal": 0
    },
    "cartDetails": [
      {
        "cartDetailsId": 1,
        "cartHeaderId": 1,
        "productId": 1,
        "product": {                    // ✅ Populated automatically
          "productId": 1,
          "name": "Laptop Dell XPS 15",
          "price": 999.99,
          "description": "High-performance laptop...",
          "imageUrl": "/images/products/..."
        },
        "count": 2
      }
    ]
  },
  "isSuccess": true,
  "message": ""
}
```

## 🔧 PowerShell Examples

### Add Item to Cart
```powershell
$body = @{
    cartHeader = @{
        userId = "customer-001"
        couponCode = ""
    }
    cartDetails = @(
        @{
            productId = 1
            count = 2
        }
    )
} | ConvertTo-Json -Depth 3

Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/CartUpsert" `
    -Method POST -Body $body -ContentType "application/json"
```

### Get Cart
```powershell
Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/GetCart/customer-001" `
    -Method GET | ConvertTo-Json -Depth 10
```

### Apply Coupon
```powershell
$body = @{
    cartHeader = @{
        userId = "customer-001"
        couponCode = "SAVE10"
    }
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/ApplyCoupon" `
    -Method POST -Body $body -ContentType "application/json"
```

## 🐛 Common Errors & Solutions

### Error 1: "The cartDto field is required"
**Cause**: Missing `[FromBody]` attribute or malformed JSON

**Solution**: 
- Ensure Content-Type is `application/json`
- Validate your JSON syntax
- Updated controller now has `[FromBody]` attribute

### Error 2: "JSON value could not be converted to System.Double"
**Cause**: Sending `product` object in cart details

**Solution**: 
- Remove the `product` object from your request
- Only send `productId` and `count`
- The controller now automatically removes product data

### Error 3: "Invalid cart data"
**Cause**: Missing required fields

**Solution**: Ensure you include:
- `cartHeader` with `userId`
- `cartDetails` array with at least one item
- Each cart detail must have `productId` and `count`

## ✅ Field Reference

### CartDto
| Field | Type | Required | Notes |
|-------|------|----------|-------|
| `cartHeader` | Object | Yes | Contains user info |
| `cartDetails` | Array | Yes | Contains cart items |

### CartHeaderDto (in request)
| Field | Type | Required | Notes |
|-------|------|----------|-------|
| `userId` | string | Yes | User identifier |
| `couponCode` | string | No | Optional coupon |

### CartDetailsDto (in request)
| Field | Type | Required | Notes |
|-------|------|----------|-------|
| `productId` | int | Yes | Product to add |
| `count` | int | Yes | Quantity (must be > 0) |
| `product` | Object | ❌ NO | Auto-populated on GET |
| `cartDetailsId` | int | ❌ NO | Auto-generated |
| `cartHeaderId` | int | ❌ NO | Auto-assigned |

## 📝 Summary

**When ADDING to cart (POST CartUpsert)**:
```json
{
  "cartHeader": { "userId": "...", "couponCode": "" },
  "cartDetails": [ { "productId": 1, "count": 2 } ]
}
```

**When GETTING cart (GET GetCart)**:
The response will include the full `product` object automatically populated from the Products API.

---

**The controller has been updated to handle these cases automatically!** ✅
