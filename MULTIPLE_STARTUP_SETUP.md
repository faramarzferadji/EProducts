# Configure Multiple Startup Projects

## Instructions:

To run ShoppingCart.API automatically along with other projects:

1. **Right-click on the Solution** in Solution Explorer
2. Select **"Configure Startup Projects..."** or **"Set Startup Projects..."**
3. Select **"Multiple startup projects"**
4. Set the following projects to **"Start"**:
   - ✅ **EProducts.Api** - Action: Start
   - ✅ **EProducts.Web** - Action: Start  
   - ✅ **ShoppingCart.API** - Action: Start
   - ⬜ MyScalar1.Auth - Action: None (unless needed)

5. Click **OK**

## Project URLs:
- **EProducts.Api**: https://localhost:7152 (Scalar: https://localhost:7152/scalar/v1)
- **EProducts.Web**: https://localhost:7127
- **ShoppingCart.API**: https://localhost:7050 (Scalar: https://localhost:7050/scalar/v1)

## After Configuration:
When you press F5 or click "Start", all three projects will launch automatically:
- EProducts.Api will open its Scalar API documentation
- EProducts.Web will open the web application
- ShoppingCart.API will open its Scalar API documentation

## Alternative: Using Command Line
You can also run all projects manually:

```powershell
# Terminal 1 - EProducts.Api
cd EProducts.Api
dotnet run

# Terminal 2 - ShoppingCart.API  
cd ShoppingCart.API
dotnet run

# Terminal 3 - EProducts.Web
cd EProducts.Web
dotnet run
```
