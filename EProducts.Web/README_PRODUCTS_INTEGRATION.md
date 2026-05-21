# EProducts.Web - Products API Integration

## Overview
This document describes the integration between EProducts.Web and EProducts.Api for managing products.

## Configuration

### API Endpoints
- **Auth API**: https://localhost:7115
- **Products API**: https://localhost:7151

### Configuration File
Location: `EProducts.Web\appsettings.json`

```json
{
  "ServiceUrls": {
    "AuthAPI": "https://localhost:7115",
    "ProductAPI": "https://localhost:7151"
  }
}
```

## Implementation Details

### Services
1. **IProductService** - Interface defining product operations
2. **ProductService** - Implementation using HttpClient to consume API

### Controller
- **ProductsController** - Handles CRUD operations for products
  - Index: List all products
  - Details: View product details
  - Create: Add new product
  - Edit: Update existing product
  - Delete: Remove product

### Views
All views include:
- Dark theme styling
- Responsive design
- Bootstrap Icons
- User-friendly forms
- Success/Error messages via TempData

## API Endpoints Used

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/Products | Get all products |
| GET | /api/Products/{id} | Get product by ID |
| GET | /api/Products/category/{category} | Get products by category |
| POST | /api/Products | Create new product |
| PUT | /api/Products/{id} | Update existing product |
| DELETE | /api/Products/{id} | Delete product |

## How to Test

### 1. Start the API
```powershell
cd C:\Users\ferad\source\repos\EProducts\EProducts.Api
   dotnet run
```

### 2. Start the Web Application
```powershell
cd C:\Users\ferad\source\repos\EProducts\EProducts.Web
   dotnet run
```

### 3. Navigate to Products
Open browser and go to: https://localhost:[port]/Products

### 4. Test Features
- ✅ View all products
- ✅ Create a new product
- ✅ View product details
- ✅ Edit product information
- ✅ Delete a product

## Features

### User Interface
- **Dark Theme**: Beautiful dark color scheme matching the site design
- **Responsive Grid**: Products displayed in responsive card layout
- **Icons**: Bootstrap Icons for visual enhancement
- **Validation**: Client and server-side validation
- **Alerts**: Success/error messages for user feedback

### Data Model
```csharp
public class ProductDto
{
    public int? ProductId { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
}
```

## Error Handling
- All service methods include try-catch blocks
- Errors are logged using ILogger
- User-friendly error messages displayed in views
- Failed operations return ResponseDTO with IsSuccess = false

## Navigation
Products link added to main navigation menu:
- Home
- **Products** (NEW)
- Privacy
- Login/Register/Logout

## Next Steps
1. Add authentication/authorization to product management
2. Implement product categories
3. Add search and filtering
4. Implement pagination for large product lists
5. Add image upload functionality
6. Implement shopping cart functionality
