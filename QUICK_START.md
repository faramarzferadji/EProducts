# Quick Start Guide

## Option 1: Using Start Scripts

### Windows (Batch):
```cmd
start-eproducts.bat
```

### Windows (PowerShell):
Run this manually in two terminals:

**Terminal 1 - API:**
```powershell
cd EProducts.Api
dotnet run --launch-profile https
```

**Terminal 2 - Web:**
```powershell
cd EProducts.Web
dotnet run
```

## Option 2: Visual Studio

1. Right-click Solution → **Properties**
2. Select **Multiple startup projects**
3. Set both to **Start**:
   - EProducts.Api (ensure "https" profile selected)
   - EProducts.Web
4. Press **F5**

## Verify It's Working

- API: https://localhost:7152
- Web: https://localhost:7127

Open your browser to: https://localhost:7127

## Create Your First Product

1. Navigate to **Products** → **Create New Product**
2. Fill in:
   - Name: "Test Product"
   - Price: 99.99
   - Description: "My first product"
   - Image: Upload or use URL
3. Click **Create Product**

✅ Product should be created successfully!
