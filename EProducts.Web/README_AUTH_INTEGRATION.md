# EProducts.Web - MyScalar1.Auth Integration

## Overview
EProducts.Web is now integrated with MyScalar1.Auth API for user authentication and registration.

## Features Implemented

### ✅ Authentication Service
- **AuthService** - HTTP client service to communicate with MyScalar1.Auth API
- **IAuthService** - Interface for dependency injection
- Supports: Register, Login, Logout

### ✅ Models (DTOs)
- `LoginRequestDTO` - Login credentials
- `RegisterRequestDTO` - Registration details
- `LoginResponseDTO` - Login response with JWT token
- `UserDTO` - User information
- `ResponseDTO` - API response wrapper

### ✅ Controllers
- **AuthController** - Handles authentication routes:
  - `GET/POST /Auth/Login` - User login
  - `GET/POST /Auth/Register` - User registration
  - `GET /Auth/Logout` - User logout

### ✅ Views
- `/Views/Auth/Login.cshtml` - Login page
- `/Views/Auth/Register.cshtml` - Registration page
- Updated `_Layout.cshtml` with Login/Register/Logout links

### ✅ Session Management
- User information stored in session after login
- Session-based authentication state
- Auto-logout functionality

## Configuration

### appsettings.json
```json
{
  "ServiceUrls": {
    "AuthAPI": "https://localhost:7115"
  }
}
```

## How to Use

### 1. Start MyScalar1.Auth API
```bash
cd MyScalar1.Auth
dotnet run
```
The API will start on `https://localhost:7115`

### 2. Start EProducts.Web
```bash
cd EProducts.Web
dotnet run
```

### 3. Navigate to:
- **Register**: `https://localhost:[port]/Auth/Register`
- **Login**: `https://localhost:[port]/Auth/Login`

### 4. User Flow:
1. User registers with email, name, and password
2. User logs in with email and password
3. JWT token and user info stored in session
4. Navigation bar shows "Welcome, [Name]" and Logout link
5. User can logout to clear session

## Session Data Stored:
- `Token` - JWT authentication token
- `UserId` - User ID
- `UserEmail` - User email address
- `UserName` - User full name
- `UserRole` - User role (Admin/Customer)

## Default Admin User (seeded in MyScalar1.Auth):
- **Email**: admin@myscalar.com
- **Password**: Admin@123
- **Role**: Admin

## API Endpoints Consumed:
- `POST /api/Auth/register` - Register new user
- `POST /api/Auth/login` - Login user
- `POST /api/Auth/logout` - Logout user

## Next Steps (Optional Enhancements):
1. Add JWT token to HTTP requests for protected endpoints
2. Create custom authorization filters
3. Add role-based access control
4. Implement remember me functionality
5. Add password recovery
6. Add user profile management

## Testing:
1. Run both projects (MyScalar1.Auth and EProducts.Web)
2. Register a new user via EProducts.Web
3. Login with the registered user
4. Check session is maintained across pages
5. Test logout functionality
