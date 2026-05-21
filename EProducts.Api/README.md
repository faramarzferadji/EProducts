# EProducts.Api - Products Management API

## 🎉 Complete Configuration

Your **EProducts.Api** is now fully configured with a complete CRUD API for product management!

---

## ✅ Features Implemented

### 1. **Database & Entity Framework**
- ✅ SQL Server LocalDB
- ✅ Entity Framework Core 10.0.5
- ✅ Code-First approach with migrations
- ✅ Products table with seed data

### 2. **API Endpoints**
- ✅ **GET** `/api/Products` - Get all products
- ✅ **GET** `/api/Products/{id}` - Get product by ID
- ✅ **GET** `/api/Products/category/{category}` - Get products by category
- ✅ **POST** `/api/Products` - Create new product
- ✅ **PUT** `/api/Products/{id}` - Update product
- ✅ **DELETE** `/api/Products/{id}` - Delete product

### 3. **Technologies**
- ✅ AutoMapper - Object mapping
- ✅ Scalar API Documentation - Beautiful API docs
- ✅ CORS - Cross-Origin Resource Sharing
- ✅ ResponseDTO pattern - Consistent responses
- ✅ Model validation with Data Annotations

### 4. **Product Model**
```csharp
- Id (int)
- Name (string, required, max 200)
- Description (string, max 1000)
- Price (decimal, required, precision 18,2)
- Stock (int, required)
- Category (string, required, max 100)
- ImageUrl (string, URL validated)
- CreatedDate (DateTime)
- UpdatedDate (DateTime?)
```

---

## 🚀 How to Run

### Step 1: Build the Project
```bash
cd EProducts.Api
dotnet build
```

### Step 2: Run the API
```bash
dotnet run
# OR press F5 in Visual Studio
```

### Step 3: Access Scalar API Documentation
The browser will automatically open to:
```
https://localhost:7151/scalar/v1
```

---

## 📊 Database

### Connection String
```json
"Server=(localdb)\\mssqllocaldb;Database=EProductsDb;Trusted_Connection=true;TrustServerCertificate=true"
```

### Seed Data (3 Products)
1. **Laptop Dell XPS 15** - $1,299.99 (Electronics)
2. **iPhone 14 Pro** - $999.99 (Electronics)
3. **Sony WH-1000XM5** - $399.99 (Audio)

### Migrations Already Applied
- ✅ InitialCreate - Creates Products table with seed data

---

## 🔧 Configuration Files

### Program.cs
- DbContext with retry logic
- AutoMapper configured
- CORS policy "AllowAll"
- Scalar API documentation
- OpenAPI/Swagger

### appsettings.json
- Connection string
- JWT options (for future auth integration)
- Logging configuration

### launchSettings.json
- HTTPS: https://localhost:7151
- HTTP: http://localhost:5097
- Auto-opens Scalar documentation

---

## 📋 API Response Format

All endpoints return `ResponseDTO`:
```json
{
  "isSuccess": true,
  "message": "Success message",
  "result": { /* data here */ }
}
```

---

## 🧪 Testing the API

### Using Scalar UI (Recommended)
1. Run the API (F5)
2. Browser opens to Scalar docs
3. Click any endpoint
4. Click "Try it out"
5. Fill parameters
6. Execute!

### Sample Requests

#### Create Product
```json
POST /api/Products
{
  "name": "Samsung Galaxy S23",
  "description": "Latest Samsung flagship",
  "price": 899.99,
  "stock": 30,
  "category": "Electronics",
  "imageUrl": "https://example.com/image.jpg"
}
```

#### Update Product
```json
PUT /api/Products/1
{
  "id": 1,
  "name": "Updated Product Name",
  "description": "Updated description",
  "price": 1399.99,
  "stock": 10,
  "category": "Electronics",
  "imageUrl": "https://example.com/updated.jpg"
}
```

---

## 🔗 Integration with Other Projects

### For EProducts.Web to consume this API:
1. Update `appsettings.json` in EProducts.Web:
```json
{
  "ServiceUrls": {
    "AuthAPI": "https://localhost:7115",
    "ProductAPI": "https://localhost:7151"
  }
}
```

2. Create ProductService similar to AuthService
3. Call the endpoints from controllers

---

## 📁 Project Structure

```
EProducts.Api/
├── Controllers/
│   └── ProductsController.cs      # CRUD endpoints
├── Data/
│   ├── AppDbContext.cs            # EF DbContext
│   └── AppDbContextFactory.cs     # Design-time factory
├── Models/
│   ├── Product.cs                 # Entity model
│   ├── ProductDTO.cs              # Data transfer object
│   └── ResponseDTO.cs             # API response wrapper
├── Profiles/
│   └── MappingProfile.cs          # AutoMapper profile
├── Migrations/
│   └── [timestamp]_InitialCreate.cs
├── Properties/
│   └── launchSettings.json        # Launch configuration
├── Program.cs                     # App configuration
├── appsettings.json               # App settings
└── EProducts.Api.csproj           # Project file
```

---

## 🎨 Scalar Themes

Current theme: **DeepSpace**

Available themes:
- `ScalarTheme.Default`
- `ScalarTheme.Alternate`
- `ScalarTheme.Moon`
- `ScalarTheme.Purple`
- `ScalarTheme.Solarized`
- `ScalarTheme.BluePlanet`
- `ScalarTheme.Saturn`
- `ScalarTheme.Kepler`
- `ScalarTheme.Mars`
- `ScalarTheme.DeepSpace` ⭐ (Current)

---

## 🛠️ NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| AutoMapper | 16.1.1 | Object mapping |
| AutoMapper.Extensions.DI | 12.0.1 | DI integration |
| EF Core | 10.0.5 | ORM |
| EF Core SQL Server | 10.0.5 | SQL provider |
| EF Core Tools | 10.0.5 | Migrations |
| ASP.NET OpenAPI | 10.0.5 | OpenAPI support |
| JWT Bearer | 10.0.5 | Auth (future) |
| Identity EF Core | 10.0.5 | Auth (future) |
| Scalar | 2.13.18 | API docs |

---

## ✅ Next Steps

1. ✅ **Run the API** - Press F5
2. ✅ **Test endpoints** - Use Scalar UI
3. ✅ **Integrate with EProducts.Web** - Consume the API
4. ⬜ **Add authentication** - Integrate with MyScalar1.Auth
5. ⬜ **Add categories endpoint** - Manage categories
6. ⬜ **Add image upload** - Handle product images
7. ⬜ **Add pagination** - For large datasets
8. ⬜ **Add search & filtering** - Advanced queries

---

## 🎉 You're Ready!

Run the API and explore the Scalar documentation! Everything is configured and ready to use.

**Default URL**: https://localhost:7151/scalar/v1
