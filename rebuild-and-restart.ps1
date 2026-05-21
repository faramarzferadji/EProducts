# Rebuild and Restart EProducts Solution
# This script stops all running instances, rebuilds the solution, and restarts the APIs

Write-Host "`n=== Rebuilding EProducts Solution ===" -ForegroundColor Cyan

# Step 1: Stop all running instances
Write-Host "`n1. Stopping all running instances..." -ForegroundColor Yellow
.\stop-all-apis.ps1

Start-Sleep -Seconds 2

# Step 2: Clean the solution
Write-Host "`n2. Cleaning solution..." -ForegroundColor Yellow
dotnet clean

# Step 3: Build the solution
Write-Host "`n3. Building solution..." -ForegroundColor Yellow
dotnet build

if ($LASTEXITCODE -ne 0) {
    Write-Host "`n❌ Build failed! Fix errors before continuing." -ForegroundColor Red
    exit 1
}

Write-Host "`n✓ Build successful!" -ForegroundColor Green

# Step 4: Apply database migrations
Write-Host "`n4. Applying database migrations..." -ForegroundColor Yellow

Write-Host "  Updating EProducts.Api database..." -ForegroundColor Gray
cd EProducts.Api
dotnet ef database update
cd ..

Write-Host "  Updating ShoppingCart.API database..." -ForegroundColor Gray
cd ShoppingCart.API
dotnet ef database update
cd ..

# Step 5: Start all projects
Write-Host "`n5. Starting all projects..." -ForegroundColor Yellow
.\start-all-projects.ps1

Write-Host "`n=== Rebuild Complete ===" -ForegroundColor Cyan
Write-Host "
All projects have been rebuilt and restarted!

The price limit is now: 0.01 - 1,000,000

Test by:
1. Navigate to http://localhost:5008/Products/Create
2. Try entering a price > 10,000 (e.g., 50,000)
3. It should be accepted!
4. Try entering a price > 1,000,000 (e.g., 2,000,000)
5. It should show error: 'Price must be between 0.01 and 1,000,000'
" -ForegroundColor White
