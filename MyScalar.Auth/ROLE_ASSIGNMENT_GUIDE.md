# Role Assignment System - MyScalar.Auth

## Overview
This authentication service implements a simplified role-based access control (RBAC) system using ASP.NET Core Identity and JWT tokens with only two roles.

## Roles
The system has exactly two roles:
- **Admin**: Full access to all features including role management
- **Customer**: Standard customer access

## Default Admin User
A default admin account is automatically created when the application starts:
- **Email**: admin@myscalar.com
- **Password**: Admin@123
- **Role**: Admin

⚠️ **IMPORTANT**: Change this password in production!

## API Endpoints

### 1. Assign Role to User (Admin Only)
**POST** `/api/auth/assign-role`

Assigns either Admin or Customer role to an existing user. This removes any existing role and assigns the new one.

**Request Body:**
```json
{
  "email": "user@example.com",
  "isAdmin": false
}
```

- `isAdmin: true` → Assigns **Admin** role
- `isAdmin: false` → Assigns **Customer** role

**Response:**
```json
{
  "isSuccess": true,
  "message": "User assigned as Customer successfully.",
  "result": null
}
```

**Authorization:** Requires Admin role
**Headers:** `Authorization: Bearer {jwt-token}`

---

### 2. Get User Role (Admin Only)
**GET** `/api/auth/user-role/{email}`

Retrieves the role assigned to a specific user.

**Example:** `/api/auth/user-role/user@example.com`

**Response:**
```json
{
  "isSuccess": true,
  "message": "User role retrieved successfully",
  "result": {
    "email": "user@example.com",
    "role": "Customer",
    "isAdmin": false
  }
}
```

**Authorization:** Requires Admin role
**Headers:** `Authorization: Bearer {jwt-token}`

---

### 3. Register User
**POST** `/api/auth/register`

Registers a new user (no role assigned by default - admin must assign role).

**Request Body:**
```json
{
  "email": "newuser@example.com",
  "name": "John Doe",
  "password": "Password123"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "message": "User registered successfully",
  "result": {
    "id": "user-guid",
    "email": "newuser@example.com",
    "name": "John Doe"
  }
}
```

---

### 4. Login
**POST** `/api/auth/login`

Authenticates a user and returns a JWT token with role claims.

**Request Body:**
```json
{
  "email": "admin@myscalar.com",
  "password": "Admin@123"
}
```

**Response:**
```json
{
  "isSuccess": true,
  "message": "Login successful",
  "result": {
    "user": {
      "id": "user-guid",
      "email": "admin@myscalar.com",
      "name": "System Administrator"
    },
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
  }
}
```

The JWT token includes role claims that can be used for authorization.

---

## How to Use Role Assignment

### Step 1: Login as Admin
```bash
POST /api/auth/login
{
  "email": "admin@myscalar.com",
  "password": "Admin@123"
}
```

Copy the JWT token from the response.

### Step 2: Create a New User
```bash
POST /api/auth/register
{
  "email": "john@example.com",
  "name": "John Smith",
  "password": "JohnPass123"
}
```

### Step 3: Assign Role to User
**To make user an Admin:**
```bash
POST /api/auth/assign-role
Authorization: Bearer {admin-jwt-token}
{
  "email": "john@example.com",
  "isAdmin": true
}
```

**To make user a Customer:**
```bash
POST /api/auth/assign-role
Authorization: Bearer {admin-jwt-token}
{
  "email": "john@example.com",
  "isAdmin": false
}
```

### Step 4: User Login with Role
Now when John logs in, his JWT token will include the assigned role.

---

## JWT Token Structure

The JWT token includes the following claims:
- `sub`: User ID
- `email`: User email
- `name`: User name
- `jti`: Token ID (GUID)
- `role`: User role (either "Admin" or "Customer")

Example decoded token:
```json
{
  "sub": "123e4567-e89b-12d3-a456-426614174000",
  "email": "john@example.com",
  "name": "John Smith",
  "role": "Customer",
  "jti": "unique-token-id",
  "iss": "myscalar-auth-api",
  "aud": "myscalar-client",
  "exp": 1234567890
}
```

---

## Using Roles in Controllers

### Require Admin Role
```csharp
[Authorize(Roles = "Admin")]
[HttpGet("admin-only")]
public IActionResult AdminOnly()
{
    return Ok("This is only accessible to Admins");
}
```

### Require Customer Role
```csharp
[Authorize(Roles = "Customer")]
[HttpGet("customer-only")]
public IActionResult CustomerOnly()
{
    return Ok("This is only accessible to Customers");
}
```

### Require Either Role (Any authenticated user)
```csharp
[Authorize(Roles = "Admin,Customer")]
[HttpGet("authenticated")]
public IActionResult Authenticated()
{
    return Ok("Any authenticated user can access this");
}
```

### Check Role in Code
```csharp
[Authorize]
[HttpGet("check-role")]
public IActionResult CheckRole()
{
    if (User.IsInRole("Admin"))
    {
        return Ok("You are an Admin");
    }
    else if (User.IsInRole("Customer"))
    {
        return Ok("You are a Customer");
    }
    return Ok("No role assigned");
}
```

---

## Testing with Scalar UI

1. Run the application (it will automatically open Scalar UI)
2. Go to `/scalar/v1`
3. Use the "Login" endpoint to get a JWT token
4. Click "Authentication" in Scalar UI and paste the token
5. All subsequent requests will include the token automatically

---

## Security Best Practices

1. **Change Default Admin Password**: Immediately after first deployment
2. **Use Strong Passwords**: Enforce password requirements in Identity options
3. **Secure JWT Secret**: Use a strong, randomly generated secret key
4. **Token Expiration**: Configure appropriate token expiry times
5. **HTTPS Only**: Always use HTTPS in production
6. **Role Validation**: Always validate roles on the server side
7. **Audit Logging**: Log role assignments and changes

---

## Troubleshooting

### "Unauthorized" Response
- Ensure you're sending the JWT token in the Authorization header
- Check if the token has expired
- Verify the user has the required role

### "User not found"
- Verify the email address is correct
- Ensure the user has been registered

### User has no role
- Admin must assign a role using the assign-role endpoint
- New users are not automatically assigned any role

---

## Database Schema

The system uses ASP.NET Core Identity tables:
- **AspNetUsers**: User accounts
- **AspNetRoles**: Available roles (Admin and Customer)
- **AspNetUserRoles**: User-to-role assignments

---

## Configuration (appsettings.json)

```json
{
  "JwtOptions": {
    "Secret": "YourSecretKeyHere",
    "Issuer": "myscalar-auth-api",
    "Audience": "myscalar-client",
    "ExpiryMinutes": 60
  }
}
```

⚠️ **Never commit production secrets to source control!**

