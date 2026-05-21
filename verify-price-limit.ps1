# Verify Price Limit Configuration
# This script checks all files to ensure the price limit is set to 1,000,000

Write-Host "`n=== Verifying Price Limit Configuration ===" -ForegroundColor Cyan

$files = @(
    "EProducts.Api\Models\Products.cs",
    "EProducts.Api\Models\Dto\ProductDto.cs",
    "EProducts.Web\Models\ProductDto.cs"
)

$allCorrect = $true

foreach ($file in $files) {
    Write-Host "`nChecking: $file" -ForegroundColor Yellow

    if (Test-Path $file) {
        $content = Get-Content $file -Raw

        # Check for old limit
        if ($content -match "Range\(0\.01,\s*10000") {
            Write-Host "  ❌ FOUND OLD LIMIT (10000)" -ForegroundColor Red
            $allCorrect = $false
        }
        # Check for new limit
        elseif ($content -match "Range\(0\.01,\s*1000000") {
            Write-Host "  ✓ Correct (1000000)" -ForegroundColor Green
        }
        else {
            Write-Host "  ⚠ No Range validation found" -ForegroundColor Yellow
        }
    }
    else {
        Write-Host "  ⚠ File not found" -ForegroundColor Yellow
    }
}

Write-Host "`n=== Verification Complete ===" -ForegroundColor Cyan

if ($allCorrect) {
    Write-Host "`n✓ All files have the correct price limit (1,000,000)!" -ForegroundColor Green
    Write-Host "`nIf you're still seeing the old error message:" -ForegroundColor Yellow
    Write-Host "1. Stop all running applications" -ForegroundColor White
    Write-Host "2. Run: .\rebuild-and-restart.ps1" -ForegroundColor White
    Write-Host "3. Clear browser cache (Ctrl+F5)" -ForegroundColor White
    Write-Host "4. Test creating a product with price > 10,000" -ForegroundColor White
}
else {
    Write-Host "`n❌ Some files still have the old limit!" -ForegroundColor Red
    Write-Host "Please update the files marked above." -ForegroundColor Yellow
}
