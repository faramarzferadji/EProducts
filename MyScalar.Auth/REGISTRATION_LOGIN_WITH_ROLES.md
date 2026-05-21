# Registration & Login with Role Assignment

## Overview
The authentication system now includes **automatic role assignment** during registration and **role information** in login responses.

---

## ✅ Key Features

1. **Registration with Role** - Users are assigned a role during registration
2. **Default Role: Customer** - By default, `isAdmin = false` (Customer role)
3. **Login with Role Info** - Login response includes role and isAdmin flag
4. **Secure Role Assignment** - Only explicit requests can create Admin accounts

---

## 📋 Registration

### Default Customer Registration

When registering without specifying `isAdmin`, users are automatically assigned the **Customer** role.

**Request:**
```json
POST /api/auth/register
{
  "email": "customer@example.com",
  "name": "John Customer",
  "password": "Customer123"
}
```

**Note:** `isAdmin` defaults to `false`, so this creates a Customer account.

**Response:**
```json
{
  "isSuccess": true,
  "message": "User registered successfully as Customer.",
  "result": {
    "user": {
      "id": "user-guid",
      "email": "customer@example.com",
      "name": "John Customer"
    },
    "role": "Customer",
    "isAdmin": false
  }
}
```

---

### Admin Registration

To register an Admin user, explicitly set `isAdmin: true`.

**Request:**
```json
POST /api/auth/register
{
  "email": "admin@example.com",
  "name": "Admin User",
  "password": "Admin123",
  "isAdmin": true
}
```

**Response:**
```json
{
  "isSuccess": true,
  "message": "User registered successfully as Admin.",
  "result": {
    "user": {
      "id": "user-guid",
      "email": "admin@example.com",
      "name": "Admin User"
    },
    "role": "Admin",
    "isAdmin": true
  }
}
```

---

## 🔐 Login

Login now returns complete role information in the response.

**Request:**
```json
POST /api/auth/login
{
  "email": "customer@example.com",
  "password": "Customer123"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "message": "Login successful.",
  "result": {
    "user": {
      "id": "user-guid",
      "email": "customer@example.com",
      "name": "John Customer"
    },
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "role": "Customer",
    "isAdmin": false
  }
}
```

---

## 📊 DTO Structures

### RegisterRequestDTO
```csharp
{
  "email": "string (required, email format)",
  "name": "string (required)",
  "password": "string (required, min 6 characters)",
  "isAdmin": "bool (optional, default: false)"
}
```

### LoginResponseDTO
```csharp
{
  "user": {
    "id": "string",
    "email": "string",
    "name": "string"
  },
  "token": "string (JWT token)",
  "role": "string (Admin or Customer)",
  "isAdmin": "bool (true for Admin, false for Customer)"
}
```

---

## 🎯 Use Cases

### 1. Register Regular Customer (Most Common)
```json
POST /api/auth/register
{
  "email": "john@example.com",
  "name": "John Doe",
  "password": "JohnPass123"
  // isAdmin not specified = defaults to false (Customer)
}
```

### 2. Register Admin User
```json
POST /api/auth/register
{
  "email": "admin@company.com",
  "name": "Administrator",
  "password": "AdminPass123",
  "isAdmin": true
}
```

### 3. Login and Get Role
```json
POST /api/auth/login
{
  "email": "john@example.com",
  "password": "JohnPass123"
}

// Response includes:
// - token (for authentication)
// - role ("Customer" or "Admin")
// - isAdmin (false or true)
```

### 4. Client-Side Role Check
```javascript
// After login, store the role information
const loginResponse = await fetch('/api/auth/login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ email, password })
});

const data = await loginResponse.json();

if (data.isSuccess) {
  const { token, role, isAdmin } = data.result;

  // Store token and role
  localStorage.setItem('token', token);
  localStorage.setItem('role', role);
  localStorage.setItem('isAdmin', isAdmin);

  // Redirect based on role
  if (isAdmin) {
    window.location.href = '/admin-dashboard';
  } else {
    window.location.href = '/customer-dashboard';
  }
}
```

---

## 🔒 Security Considerations

### 1. Default is Customer
- By design, `isAdmin` defaults to `false`
- Prevents accidental Admin account creation
- Must explicitly set `isAdmin: true` to create Admin

### 2. Role Assignment Control
- Consider restricting Admin registration to existing Admins only
- Add authorization to the register endpoint if needed:

```csharp
[HttpPost("register")]
// Uncomment to require Admin role for creating Admin accounts
// [Authorize(Roles = "Admin")]
public async Task<ActionResult<ResponseDTO>> Register([FromBody] RegisterRequestDTO model)
{
    // Optional: Additional check for Admin creation
    if (model.IsAdmin && !User.IsInRole("Admin"))
    {
        return Forbid(); // Only Admins can create Admin accounts
    }

    var result = await _authService.RegisterAsync(model);
    return result.IsSuccess ? Ok(result) : BadRequest(result);
}
```

### 3. Role Included in JWT Token
- The JWT token includes role claims
- Server-side validation still required
- Don't trust client-side role information alone

---

## 📝 Complete Workflow Example

### Scenario: New Customer Registration and Login

**Step 1: Register Customer**
```bash
curl -X POST "https://localhost:7XXX/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "newcustomer@example.com",
    "name": "New Customer",
    "password": "Customer123"
  }'
```

Response confirms Customer role:
```json
{
  "isSuccess": true,
  "message": "User registered successfully as Customer.",
  "result": {
    "role": "Customer",
    "isAdmin": false
  }
}
```

**Step 2: Login**
```bash
curl -X POST "https://localhost:7XXX/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "newcustomer@example.com",
    "password": "Customer123"
  }'
```

Response includes JWT token and role:
```json
{
  "isSuccess": true,
  "message": "Login successful.",
  "result": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "role": "Customer",
    "isAdmin": false
  }
}
```

**Step 3: Use Token in Subsequent Requests**
```bash
curl -X GET "https://localhost:7XXX/api/customer/profile" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

---

## 🧪 Testing with PowerShell

```powershell
# Register a Customer (default)
$registerCustomer = @{
    email = "customer@test.com"
    name = "Test Customer"
    password = "Test123"
} | ConvertTo-Json

$regResponse = Invoke-RestMethod -Uri "https://localhost:7XXX/api/auth/register" `
    -Method Post `
    -ContentType "application/json" `
    -Body $registerCustomer

Write-Host "Registered as: $($regResponse.result.role)"

# Login
$loginData = @{
    email = "customer@test.com"
    password = "Test123"
} | ConvertTo-Json

$loginResponse = Invoke-RestMethod -Uri "https://localhost:7XXX/api/auth/login" `
    -Method Post `
    -ContentType "application/json" `
    -Body $loginData

Write-Host "Login Role: $($loginResponse.result.role)"
Write-Host "Is Admin: $($loginResponse.result.isAdmin)"
Write-Host "Token: $($loginResponse.result.token)"
```

---

## 📋 Summary

| Feature | Description |
|---------|-------------|
| **Default Role** | Customer (`isAdmin: false`) |
| **Registration** | Assigns role immediately |
| **Login Response** | Includes `role` and `isAdmin` |
| **JWT Token** | Contains role claims |
| **Security** | Explicit opt-in for Admin creation |

---

## ✅ Benefits

1. **Immediate Role Assignment** - No need for separate role assignment step
2. **Client Knows Role** - Can show/hide UI elements based on role
3. **Secure Default** - Customers by default, Admins require explicit flag
4. **Complete Info** - Login response has everything client needs
5. **Flexible** - Can still change roles later via assign-role endpoint

---

## 🔄 Role Changes

Users can still have their roles changed after registration using the assign-role endpoint:

```json
POST /api/auth/assign-role
Authorization: Bearer {admin-token}
{
  "email": "customer@test.com",
  "isAdmin": true  // Promote to Admin
}
```

This overrides the initial role assigned during registration.
