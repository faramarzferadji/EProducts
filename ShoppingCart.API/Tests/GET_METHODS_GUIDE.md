# ShoppingCart.API - GET Methods Guide

## 📖 Two Ways to Get a Cart

### Method 1: Get Cart by User ID (Recommended)
**Endpoint**: `GET /api/Cart/GetCart/{userId}`

**Use this when**: You know the user's ID (like username, email, or user identifier)

**Example**:
```http
GET http://localhost:5160/api/Cart/GetCart/test-user-123
```

**PowerShell**:
```powershell
Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/GetCart/test-user-123"
```

---

### Method 2: Get Cart by Cart Header ID (New!)
**Endpoint**: `GET /api/Cart/GetCartById/{cartHeaderId}`

**Use this when**: You know the cart's database ID (integer)

**Example**:
```http
GET http://localhost:5160/api/Cart/GetCartById/1
```

**PowerShell**:
```powershell
Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/GetCartById/1"
```

---

## ❌ Common Mistakes

### Mistake 1: Using Cart ID instead of User ID
```http
# ❌ WRONG - This won't work if you don't have a user with ID "1"
GET http://localhost:5160/api/Cart/GetCart/1

# ✅ CORRECT - Use the actual userId
GET http://localhost:5160/api/Cart/GetCart/test-user-123

# OR use the new GetCartById endpoint
GET http://localhost:5160/api/Cart/GetCartById/1
```

### Mistake 2: Cart Doesn't Exist
If you try to get a cart that doesn't exist, you'll now get a clear message:

**Response**:
```json
{
  "result": null,
  "isSuccess": false,
  "message": "No cart found for user: some-user-id"
}
```

---

## 🔍 Understanding the Difference

### userId (string)
- This is the **user identifier** (like username, email, customer ID)
- Example: `"customer-001"`, `"john@email.com"`, `"test-user-123"`
- Used when creating a cart via CartUpsert

### cartHeaderId (integer)
- This is the **database primary key** for the cart
- Example: `1`, `2`, `3`
- Auto-generated when cart is created
- You can find this in the response when you create or get a cart

---

## 📋 Complete Workflow Example

### Step 1: Create a cart for a user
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

**Response** (note the cartHeaderId):
```json
{
  "result": {
    "cartHeader": {
      "cartHeaderId": 1,  // ← This is the cart ID
      "userId": "customer-001"  // ← This is the user ID
    },
    "cartDetails": [...]
  },
  "isSuccess": true,
  "message": "Cart updated successfully"
}
```

### Step 2a: Get cart by userId
```http
GET http://localhost:5160/api/Cart/GetCart/customer-001
```

### Step 2b: Or get cart by cartHeaderId
```http
GET http://localhost:5160/api/Cart/GetCartById/1
```

Both will return the same cart!

---

## 🧪 Testing Scenarios

### Scenario 1: User has no cart yet
```http
GET http://localhost:5160/api/Cart/GetCart/new-customer
```

**Response**:
```json
{
  "result": null,
  "isSuccess": false,
  "message": "No cart found for user: new-customer"
}
```

### Scenario 2: User has an active cart
```http
GET http://localhost:5160/api/Cart/GetCart/customer-001
```

**Response**:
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
        "productId": 1,
        "product": {
          "productId": 1,
          "name": "Laptop Dell XPS 15",
          "price": 999.99,
          "description": "...",
          "imageUrl": "..."
        },
        "count": 2
      }
    ]
  },
  "isSuccess": true,
  "message": "Cart retrieved successfully"
}
```

### Scenario 3: Get by cart ID
```http
GET http://localhost:5160/api/Cart/GetCartById/1
```

**Response**: Same as Scenario 2

---

## 🎯 When to Use Which Method?

### Use `GetCart/{userId}`:
- ✅ In your web application (you know the logged-in user's ID)
- ✅ When user is browsing and you want to show their cart
- ✅ Most common use case

### Use `GetCartById/{cartHeaderId}`:
- ✅ In admin panel (managing specific carts)
- ✅ When you have the cart ID from another operation
- ✅ For debugging or direct database operations

---

## 🔧 PowerShell Testing

### Test both methods:
```powershell
# Create a cart first
$body = @{
    cartHeader = @{
        userId = "test-user"
        couponCode = ""
    }
    cartDetails = @(
        @{ productId = 1; count = 2 }
    )
} | ConvertTo-Json -Depth 3

$createResponse = Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/CartUpsert" `
    -Method POST -Body $body -ContentType "application/json"

Write-Host "Cart created with ID: $($createResponse.result.cartHeader.cartHeaderId)"

# Get by userId
$cartByUser = Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/GetCart/test-user"
Write-Host "Got cart by userId: $($cartByUser.result.cartHeader.cartHeaderId)"

# Get by cartHeaderId
$cartById = Invoke-RestMethod -Uri "http://localhost:5160/api/Cart/GetCartById/$($createResponse.result.cartHeader.cartHeaderId)"
Write-Host "Got cart by ID: $($cartById.result.cartHeader.cartHeaderId)"
```

---

## ✅ Improvements Made

1. **Better Error Handling**:
   - No more crashes when cart doesn't exist
   - Clear error messages

2. **Two GET Methods**:
   - `GetCart/{userId}` - By user ID (string)
   - `GetCartById/{cartHeaderId}` - By cart ID (integer)

3. **Success Messages**:
   - Now returns "Cart retrieved successfully" on success

4. **Async Improvements**:
   - Uses `FirstOrDefaultAsync` instead of `First`
   - Better null checking

---

## 📝 Summary

**If you want to get cart for user "test-user-123"**:
```http
GET http://localhost:5160/api/Cart/GetCart/test-user-123
```

**If you want to get cart with database ID 1**:
```http
GET http://localhost:5160/api/Cart/GetCartById/1
```

**The GET method is now fixed and won't crash when cart doesn't exist!** ✅
